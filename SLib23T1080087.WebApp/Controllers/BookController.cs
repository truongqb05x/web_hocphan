
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Entities;
using SLib23T1080087.Models.InputModels;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class BookController(
        BookService bookService,
        AuthorService authorService,
        CategoryService categoryService,
        PublisherService publisherService,
        LanguageService languageService,
        IWebHostEnvironment env) : Controller
    {
        private const string CoverUploadFolder = "/uploads/books/";
        private const long MaxCoverFileSizeBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedCoverExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };
        public async Task<IActionResult> Index(
            string? keyword,
            int? categoryId,
            int? authorId,
            bool? isActive,
            string? availabilityFilter,
            string? sortBy,
            int page = 1,
            int pageSize = 10)
        {
            var filter = new BookFilterInput
            {
                Keyword = keyword,
                CategoryId = categoryId,
                AuthorId = authorId,
                IsActive = isActive,
                AvailabilityFilter = availabilityFilter,
                SortBy = sortBy,
                Page = page,
                PageSize = pageSize
            };

            var result = await bookService.SearchAsync(filter);

            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;
            ViewBag.AuthorId = authorId;
            ViewBag.IsActive = isActive;
            ViewBag.AvailabilityFilter = availabilityFilter;
            ViewBag.SortBy = sortBy;

            await LoadOptionsAsync();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var detail = await bookService.GetDetailAsync(id);

            if (detail == null)
                return NotFound();

            return View(detail);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadOptionsAsync();

            return View(new BookInput());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookInput input, IFormFile? coverImageFile)
        {
            string? uploadedCoverPath = null;

            try
            {
                if (coverImageFile != null && coverImageFile.Length > 0)
                {
                    uploadedCoverPath = await SaveCoverImageAsync(coverImageFile);
                    input.CoverImagePath = uploadedCoverPath;
                }

                var bookId = await bookService.AddAsync(input);

                TempData["SuccessMessage"] =
                    $"Thêm đầu sách thành công. Mã đầu sách: {bookId}";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                if (uploadedCoverPath != null)
                {
                    DeleteCoverImageIfLocal(uploadedCoverPath);
                    input.CoverImagePath = null;
                }

                ViewBag.ErrorMessage = ex.Message;
                await LoadOptionsAsync();

                return View(input);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await bookService.GetAsync(id);

            if (book == null)
                return NotFound();

            var input = new BookInput
            {
                BookId = book.BookId,
                ISBN = book.ISBN,
                Title = book.Title,
                Subtitle = book.Subtitle,
                PublisherId = book.PublisherId,
                LanguageId = book.LanguageId,
                PublicationYear = book.PublicationYear,
                Edition = book.Edition,
                Description = book.Description,
                PageCount = book.PageCount,
                CoverImagePath = book.CoverImagePath,
                IsActive = book.IsActive,
                CategoryIds = book.CategoryIds,
                AuthorIds = book.AuthorIds
            };

            await LoadOptionsAsync();

            return View(input);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            BookInput input,
            IFormFile? coverImageFile,
            bool removeCoverImage = false)
        {
            string? uploadedCoverPath = null;
            var existingBook = input.BookId > 0
                ? await bookService.GetAsync(input.BookId)
                : null;
            var oldCoverPath = existingBook?.CoverImagePath ?? input.CoverImagePath;

            try
            {
                if (coverImageFile != null && coverImageFile.Length > 0)
                {
                    uploadedCoverPath = await SaveCoverImageAsync(coverImageFile);
                    input.CoverImagePath = uploadedCoverPath;
                }
                else if (removeCoverImage)
                {
                    input.CoverImagePath = null;
                }
                else
                {
                    input.CoverImagePath = oldCoverPath;
                }

                await bookService.UpdateAsync(input);

                if ((uploadedCoverPath != null || removeCoverImage) &&
                    !string.Equals(oldCoverPath, input.CoverImagePath, StringComparison.OrdinalIgnoreCase))
                {
                    DeleteCoverImageIfLocal(oldCoverPath);
                }

                TempData["SuccessMessage"] =
                    "Cập nhật đầu sách thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                if (uploadedCoverPath != null)
                {
                    DeleteCoverImageIfLocal(uploadedCoverPath);
                }

                input.CoverImagePath = oldCoverPath;
                ViewBag.ErrorMessage = ex.Message;
                await LoadOptionsAsync();

                return View(input);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var info = await bookService.GetDeleteInfoAsync(id);

            if (info == null)
                return NotFound();

            return View(info);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int bookId,
            bool confirmRelations = false)
        {
            try
            {
                var book = bookId > 0
                    ? await bookService.GetAsync(bookId)
                    : null;

                await bookService.DeleteAsync(
                    bookId, confirmRelations);

                DeleteCoverImageIfLocal(book?.CoverImagePath);

                TempData["SuccessMessage"] =
                    "Xóa đầu sách thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return RedirectToAction(
                    nameof(Delete), new { id = bookId });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickAddAuthor([FromForm] string? name)
        {
            var trimmedName = name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedName))
                return BadRequest(new { message = "Tên tác giả không được để trống." });

            if (trimmedName.Length > 200)
                return BadRequest(new { message = "Tên tác giả không được vượt quá 200 ký tự." });

            var existing = (await authorService.ListAsync())
                .FirstOrDefault(a => string.Equals(a.AuthorName.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
                return Conflict(new { message = $"Tác giả \"{existing.AuthorName}\" đã tồn tại.", id = existing.AuthorId, name = existing.AuthorName });

            var author = new Author
            {
                AuthorName = trimmedName,
                IsActive = true
            };

            await authorService.AddAsync(author);

            return Json(new { id = author.AuthorId, name = author.AuthorName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickAddCategory([FromForm] string? name)
        {
            var trimmedName = name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedName))
                return BadRequest(new { message = "Tên thể loại không được để trống." });

            if (trimmedName.Length > 150)
                return BadRequest(new { message = "Tên thể loại không được vượt quá 150 ký tự." });

            var existing = (await categoryService.ListAsync())
                .FirstOrDefault(c => string.Equals(c.CategoryName.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
                return Conflict(new { message = $"Thể loại \"{existing.CategoryName}\" đã tồn tại.", id = existing.CategoryId, name = existing.CategoryName });

            var category = new Category
            {
                CategoryName = trimmedName,
                IsActive = true
            };

            await categoryService.AddAsync(category);

            return Json(new { id = category.CategoryId, name = category.CategoryName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBookAuthors([FromForm] int bookId, [FromForm] List<int>? authorIds)
        {
            try
            {
                await bookService.UpdateAuthorsAsync(bookId, authorIds ?? new List<int>());
                return Json(new { success = true, message = "Đã lưu danh sách tác giả vào CSDL." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBookCategories([FromForm] int bookId, [FromForm] List<int>? categoryIds)
        {
            try
            {
                await bookService.UpdateCategoriesAsync(bookId, categoryIds ?? new List<int>());
                return Json(new { success = true, message = "Đã lưu danh sách thể loại vào CSDL." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckIsbn(string? isbn, int? excludeBookId = null)
        {
            var existing = await bookService.FindByIsbnAsync(isbn, excludeBookId);
            if (existing == null)
                return Json(new { exists = false });

            return Json(new
            {
                exists = true,
                bookId = existing.BookId,
                title = existing.Title
            });
        }

        [HttpGet]
        public async Task<IActionResult> LookupIsbn(string? isbn)
        {
            var cleanIsbn = Regex.Replace(isbn ?? string.Empty, @"[^0-9Xx]", "");
            if (cleanIsbn.Length is not (10 or 13))
            {
                return BadRequest(new { message = "Vui lòng nhập ISBN hợp lệ (10 hoặc 13 ký tự)." });
            }

            try
            {
                using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("SLib23T1080087/1.0");

                var apiUrl = $"https://openlibrary.org/api/books?bibkeys=ISBN:{cleanIsbn}&format=json&jscmd=data";
                var json = await httpClient.GetStringAsync(apiUrl);

                using var doc = JsonDocument.Parse(json);
                var key = $"ISBN:{cleanIsbn}";
                if (!doc.RootElement.TryGetProperty(key, out var bookObj))
                {
                    return NotFound(new { message = $"Không tìm thấy dữ liệu thư mục cho ISBN {cleanIsbn}." });
                }

                var title = bookObj.TryGetProperty("title", out var tEl) ? tEl.GetString() : null;
                var subtitle = bookObj.TryGetProperty("subtitle", out var stEl) ? stEl.GetString() : null;
                int? pageCount = bookObj.TryGetProperty("number_of_pages", out var pEl) && pEl.TryGetInt32(out var pVal)
                    ? pVal
                    : null;

                int? publishYear = null;
                if (bookObj.TryGetProperty("publish_date", out var pdEl))
                {
                    var match = Regex.Match(pdEl.GetString() ?? string.Empty, @"\b(1\d{3}|20\d{2})\b");
                    if (match.Success && int.TryParse(match.Value, out var yr))
                        publishYear = yr;
                }

                string? publisherName = null;
                if (bookObj.TryGetProperty("publishers", out var pubsEl) &&
                    pubsEl.ValueKind == JsonValueKind.Array &&
                    pubsEl.GetArrayLength() > 0 &&
                    pubsEl[0].TryGetProperty("name", out var pubNameEl))
                {
                    publisherName = pubNameEl.GetString();
                }

                var authors = new List<string>();
                if (bookObj.TryGetProperty("authors", out var authsEl) &&
                    authsEl.ValueKind == JsonValueKind.Array)
                {
                    foreach (var a in authsEl.EnumerateArray())
                    {
                        if (a.TryGetProperty("name", out var anEl) && !string.IsNullOrWhiteSpace(anEl.GetString()))
                        {
                            authors.Add(anEl.GetString()!);
                        }
                    }
                }

                return Json(new
                {
                    title,
                    subtitle,
                    publishYear,
                    pageCount,
                    publisherName,
                    authors
                });
            }
            catch
            {
                return StatusCode(503, new { message = "Không thể kết nối dịch vụ tra cứu ISBN trực tuyến lúc này." });
            }
        }

        private async Task LoadOptionsAsync()
        {
            ViewBag.Authors = await authorService.ListAsync();
            ViewBag.Categories = await categoryService.ListAsync();
            ViewBag.Publishers = await publisherService.ListAsync();
            ViewBag.Languages = await languageService.ListAsync();
        }

        private async Task<string> SaveCoverImageAsync(IFormFile file)
        {
            if (file.Length > MaxCoverFileSizeBytes)
                throw new Exception("Kích thước ảnh bìa không được vượt quá 5MB.");

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedCoverExtensions.Contains(extension))
                throw new Exception("Định dạng ảnh bìa không hợp lệ. Chỉ chấp nhận .jpg, .jpeg, .png, .gif, .webp.");

            if (!string.IsNullOrWhiteSpace(file.ContentType) &&
                !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Tệp tải lên phải là tệp hình ảnh hợp lệ.");
            }

            var webRoot = env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(env.ContentRootPath, "wwwroot");
            }

            var uploadDir = Path.Combine(webRoot, "uploads", "books");
            Directory.CreateDirectory(uploadDir);

            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var fullPath = Path.Combine(uploadDir, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"{CoverUploadFolder}{fileName}";
        }

        private void DeleteCoverImageIfLocal(string? coverImagePath)
        {
            if (string.IsNullOrWhiteSpace(coverImagePath) ||
                !coverImagePath.StartsWith(CoverUploadFolder, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var webRoot = env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(env.ContentRootPath, "wwwroot");
            }

            var uploadDir = Path.GetFullPath(Path.Combine(webRoot, "uploads", "books"));
            var relativeFileName = coverImagePath[CoverUploadFolder.Length..].TrimStart('/', '\\');
            if (string.IsNullOrWhiteSpace(relativeFileName))
                return;

            var targetPath = Path.GetFullPath(Path.Combine(uploadDir, relativeFileName));
            if (!targetPath.StartsWith(uploadDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                return;

            if (System.IO.File.Exists(targetPath))
            {
                System.IO.File.Delete(targetPath);
            }
        }
    }
}
