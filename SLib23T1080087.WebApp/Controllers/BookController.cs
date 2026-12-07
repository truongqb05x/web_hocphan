
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class BookController(
        BookService bookService,
        AuthorService authorService,
        CategoryService categoryService,
        PublisherService publisherService,
        LanguageService languageService) : Controller
    {
        public async Task<IActionResult> Index(
            string? keyword,
            int? categoryId,
            int? authorId,
            bool? isActive,
            int page = 1,
            int pageSize = 10)
        {
            var filter = new BookFilterInput
            {
                Keyword = keyword,
                CategoryId = categoryId,
                AuthorId = authorId,
                IsActive = isActive,
                Page = page,
                PageSize = pageSize
            };

            var result = await bookService.SearchAsync(filter);

            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;
            ViewBag.AuthorId = authorId;
            ViewBag.IsActive = isActive;

            await LoadOptionsAsync();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadOptionsAsync();

            return View(new BookInput());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookInput input)
        {
            try
            {
                var bookId = await bookService.AddAsync(input);

                TempData["SuccessMessage"] =
                    $"Thêm đầu sách thành công. Mã đầu sách: {bookId}";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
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
        public async Task<IActionResult> Edit(BookInput input)
        {
            try
            {
                await bookService.UpdateAsync(input);

                TempData["SuccessMessage"] =
                    "Cập nhật đầu sách thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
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
                await bookService.DeleteAsync(
                    bookId, confirmRelations);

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

        private async Task LoadOptionsAsync()
        {
            ViewBag.Authors = await authorService.ListAsync();
            ViewBag.Categories = await categoryService.ListAsync();
            ViewBag.Publishers = await publisherService.ListAsync();
            ViewBag.Languages = await languageService.ListAsync();
        }
    }
}
