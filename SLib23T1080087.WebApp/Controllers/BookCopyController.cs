
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class BookCopyController(
        BookCopyService bookCopyService,
        BookService bookService,
        LocationService locationService) : Controller
    {
        /// <summary>
        /// Danh sách bản sao sách.
        /// </summary>
        public async Task<IActionResult> Index(
            string? keyword,
            int? bookId,
            int? locationId,
            string? copyStatus,
            string? copyCondition,
            int page = 1,
            int pageSize = 10)
        {
            var filter = new BookCopyFilterInput
            {
                Keyword = keyword,
                BookId = bookId,
                LocationId = locationId,
                CopyStatus = copyStatus,
                CopyCondition = copyCondition,
                Page = page,
                PageSize = pageSize
            };

            var result = await bookCopyService.SearchAsync(filter);

            ViewBag.Keyword = keyword;
            ViewBag.BookId = bookId;
            ViewBag.LocationId = locationId;
            ViewBag.CopyStatus = copyStatus;
            ViewBag.CopyCondition = copyCondition;
            ViewBag.PageSize = filter.PageSize;

            await LoadOptionsAsync();

            return View(result);
        }

        /// <summary>
        /// Hiển thị form thêm bản sao.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create(int? bookId = null)
        {
            await LoadOptionsAsync();

            return View(new BookCopyInput
            {
                BookId = bookId ?? 0,
                CopyCondition = "Good",
                CopyStatus = "Available"
            });
        }

        /// <summary>
        /// Xử lý thêm bản sao.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCopyInput input)
        {
            try
            {
                await bookCopyService.AddAsync(input);

                TempData["Success"] = "Thêm bản sao sách thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                await LoadOptionsAsync();

                return View(input);
            }
        }

        /// <summary>
        /// Hiển thị form thêm hàng loạt bản sao sách.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> CreateBulk(int? bookId = null)
        {
            var startNumber = await bookCopyService.GetSuggestedStartNumberAsync("BC-");
            await LoadOptionsAsync();

            return View(new BookCopyBulkInput
            {
                BookId = bookId ?? 0,
                BarcodePrefix = "BC-",
                StartNumber = startNumber,
                NumberPadding = 6,
                Quantity = 10,
                AcquisitionDate = DateTime.Today,
                CopyCondition = "Good",
                CopyStatus = "Available"
            });
        }

        /// <summary>
        /// Gợi ý số bắt đầu tiếp theo theo tiền tố mã vạch.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> NextBarcodeStart(string? prefix)
        {
            var startNumber = await bookCopyService.GetSuggestedStartNumberAsync(prefix ?? string.Empty);
            return Json(new { startNumber });
        }

        /// <summary>
        /// Xử lý thêm hàng loạt bản sao sách.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBulk(BookCopyBulkInput input)
        {
            try
            {
                var (count, firstBarcode, lastBarcode) = await bookCopyService.AddBulkAsync(input);

                TempData["Success"] = count == 1
                    ? $"Đã thêm thành công 1 bản sao ({firstBarcode})."
                    : $"Đã thêm thành công {count} bản sao ({firstBarcode} → {lastBarcode}).";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                await LoadOptionsAsync();

                return View(input);
            }
        }

        /// <summary>
        /// Hiển thị form cập nhật bản sao.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var copy = await bookCopyService.GetAsync(id);

            if (copy == null)
                return NotFound();

            var input = new BookCopyInput
            {
                BookCopyId = copy.BookCopyId,
                BookId = copy.BookId,
                Barcode = copy.Barcode,
                LocationId = copy.LocationId,
                AcquisitionDate = copy.AcquisitionDate,
                AcquisitionPrice = copy.AcquisitionPrice,
                CopyCondition = copy.CopyCondition,
                CopyStatus = copy.CopyStatus,
                Notes = copy.Notes
            };

            await LoadOptionsAsync();

            return View(input);
        }

        /// <summary>
        /// Xử lý cập nhật bản sao.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BookCopyInput input)
        {
            try
            {
                await bookCopyService.UpdateAsync(input);

                TempData["Success"] = "Cập nhật bản sao sách thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                await LoadOptionsAsync();

                return View(input);
            }
        }

        /// <summary>
        /// Hiển thị thông tin trước khi xóa.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var info = await bookCopyService.GetDeleteInfoAsync(id);

            if (info == null)
                return NotFound();

            return View(info);
        }

        /// <summary>
        /// Xử lý xóa bản sao.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int bookCopyId)
        {
            try
            {
                await bookCopyService.DeleteAsync(bookCopyId);

                TempData["Success"] = "Xóa bản sao sách thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    nameof(Delete), new { id = bookCopyId });
            }
        }

        /// <summary>
        /// Nạp dữ liệu cho các ô chọn đầu sách và vị trí.
        /// </summary>
        private async Task LoadOptionsAsync()
        {
            var books = await bookService.SearchAsync(
                new BookFilterInput
                {
                    IsActive = true,
                    Page = 1,
                    PageSize = 100
                });

            ViewBag.Books = books.Items;

            ViewBag.Locations = await locationService.ListAsync();

            ViewBag.CopyConditions = new[]
            {
                new { Value = "New", Text = "Mới" },
                new { Value = "Good", Text = "Tốt" },
                new { Value = "Fair", Text = "Trung bình" },
                new { Value = "Damaged", Text = "Hư hỏng" }
            };

            ViewBag.CopyStatuses = new[]
            {
                new { Value = "Available", Text = "Có sẵn" },
                new { Value = "OnLoan", Text = "Đang được mượn" },
                new { Value = "Reserved", Text = "Đã đặt trước" },
                new { Value = "Lost", Text = "Đã mất" },
                new { Value = "Withdrawn", Text = "Ngừng lưu thông" }
            };
        }
    }
}
