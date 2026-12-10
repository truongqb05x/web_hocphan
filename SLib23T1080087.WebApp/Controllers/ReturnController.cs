using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class ReturnController(
        LoanService loanService,
        MemberService memberService) : Controller
    {
        public async Task<IActionResult> Index(
            string? keyword,
            int? memberId,
            bool onlyOverdue = false,
            int page = 1,
            int pageSize = 10)
        {
            var result = await loanService.GetBorrowedItemsAsync(
                keyword, memberId, onlyOverdue, page, pageSize);

            ViewBag.Keyword = keyword;
            ViewBag.MemberId = memberId;
            ViewBag.OnlyOverdue = onlyOverdue;
            ViewBag.PageSize = result.PageSize;

            var members = await memberService.SearchAsync(new MemberFilterInput
            {
                Page = 1,
                PageSize = 100
            });
            ViewBag.Members = members.Items;

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> LookupByBarcode(string? barcode)
        {
            var trimmed = barcode?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed))
                return BadRequest(new { message = "Vui lòng nhập hoặc quét mã vạch bản sao." });

            var item = await loanService.GetBorrowedItemByBarcodeAsync(trimmed);
            if (item == null)
                return NotFound(new { message = $"Không tìm thấy bản sao đang mượn có mã vạch \"{trimmed}\"." });

            return Json(new
            {
                item.LoanItemId,
                item.LoanId,
                item.LoanCode,
                item.BookCopyId,
                item.Barcode,
                item.BookTitle,
                item.MemberCode,
                item.MemberFullName,
                dueAt = item.DueAt.ToString("dd/MM/yyyy"),
                item.IsOverdue,
                item.OverdueDays,
                item.CurrentCopyCondition
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessReturn(ReturnItemInput input)
        {
            try
            {
                await loanService.ReturnItemsAsync(new[] { input });
                TempData["SuccessMessage"] = input.ItemStatus == "Lost"
                    ? "Đã ghi nhận báo mất bản sao."
                    : "Đã xử lý trả sách thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessBatchReturn(
            int[]? loanItemIds,
            string returnCondition = "Good",
            string? notes = null)
        {
            try
            {
                var ids = (loanItemIds ?? Array.Empty<int>()).Where(id => id > 0).Distinct().ToList();
                var inputs = ids.Select(id => new ReturnItemInput
                {
                    LoanItemId = id,
                    ItemStatus = "Returned",
                    ReturnCondition = returnCondition,
                    Notes = notes
                });

                var count = await loanService.ReturnItemsAsync(inputs);
                TempData["SuccessMessage"] = $"Đã xử lý trả thành công {count} bản sao.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
