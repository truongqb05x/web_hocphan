using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class BorrowingController(
        LoanService loanService,
        MemberService memberService,
        BookCopyService bookCopyService) : Controller
    {
        public async Task<IActionResult> Index(
            string? keyword,
            int? memberId,
            string? loanStatus,
            bool onlyOverdue = false,
            int page = 1,
            int pageSize = 10)
        {
            var filter = new LoanFilterInput
            {
                Keyword = keyword,
                MemberId = memberId,
                LoanStatus = loanStatus,
                OnlyOverdue = onlyOverdue,
                Page = page,
                PageSize = pageSize
            };

            var result = await loanService.SearchLoansAsync(filter);

            ViewBag.Keyword = keyword;
            ViewBag.MemberId = memberId;
            ViewBag.LoanStatus = loanStatus;
            ViewBag.OnlyOverdue = onlyOverdue;
            ViewBag.PageSize = filter.PageSize;

            var members = await memberService.SearchAsync(new MemberFilterInput { Page = 1, PageSize = 100 });
            ViewBag.Members = members.Items;

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId = null)
        {
            await LoadCreateOptionsAsync();

            var input = new BorrowCreateInput
            {
                MemberId = memberId ?? 0
            };

            if (memberId.HasValue && memberId.Value > 0)
            {
                ViewBag.InitialMemberSummary = await loanService.GetMemberBorrowSummaryAsync(memberId.Value);
            }

            return View(input);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowCreateInput input)
        {
            try
            {
                if (int.TryParse(User.GetUserData()?.UserId, out var employeeId) && employeeId > 0)
                {
                    input.EmployeeId = employeeId;
                }

                var (loanId, loanCode) = await loanService.CreateLoanAsync(input);

                TempData["SuccessMessage"] = $"Lập phiếu mượn thành công. Mã phiếu: {loanCode}";

                return RedirectToAction(nameof(Details), new { id = loanId });
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                await LoadCreateOptionsAsync();

                if (input.MemberId > 0)
                {
                    ViewBag.InitialMemberSummary = await loanService.GetMemberBorrowSummaryAsync(input.MemberId);
                }

                return View(input);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var detail = await loanService.GetLoanDetailAsync(id);
            if (detail == null)
                return NotFound();

            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RenewItem(int loanId, int loanItemId)
        {
            try
            {
                await loanService.RenewLoanItemAsync(loanItemId);
                TempData["SuccessMessage"] = "Gia hạn sách thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = loanId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int loanId, string? reason)
        {
            try
            {
                await loanService.CancelLoanAsync(loanId, reason);
                TempData["SuccessMessage"] = "Đã hủy phiếu mượn và hoàn trả trạng thái bản sao.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = loanId });
        }

        [HttpGet]
        public async Task<IActionResult> LookupMember(int? memberId = null, string? memberCode = null)
        {
            var summary = memberId.HasValue && memberId.Value > 0
                ? await loanService.GetMemberBorrowSummaryAsync(memberId.Value)
                : await loanService.GetMemberBorrowSummaryByCodeAsync(memberCode);

            if (summary == null)
                return NotFound(new { message = "Không tìm thấy độc giả." });

            return Json(summary);
        }

        [HttpGet]
        public async Task<IActionResult> LookupAvailableCopy(string? barcode)
        {
            var trimmed = barcode?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed))
                return BadRequest(new { message = "Vui lòng nhập hoặc quét mã vạch bản sao." });

            var result = await bookCopyService.SearchAsync(new BookCopyFilterInput
            {
                Keyword = trimmed,
                Page = 1,
                PageSize = 20
            });

            var copy = result.Items.FirstOrDefault(x =>
                string.Equals(x.Barcode, trimmed, StringComparison.OrdinalIgnoreCase));

            if (copy == null)
                return NotFound(new { message = $"Không tìm thấy bản sao có mã vạch \"{trimmed}\"." });

            if (copy.CopyStatus != "Available")
                return BadRequest(new { message = $"Bản sao \"{copy.Barcode}\" ({copy.BookTitle}) hiện không ở trạng thái có sẵn." });

            if (copy.CopyCondition == "Damaged")
                return BadRequest(new { message = $"Bản sao \"{copy.Barcode}\" ({copy.BookTitle}) đang bị hư hỏng, không thể cho mượn." });

            return Json(new
            {
                copy.BookCopyId,
                copy.Barcode,
                copy.BookId,
                copy.BookTitle,
                copy.LocationName,
                copy.CopyCondition
            });
        }

        private async Task LoadCreateOptionsAsync()
        {
            var members = await memberService.SearchAsync(new MemberFilterInput
            {
                MemberStatus = "Active",
                Page = 1,
                PageSize = 100
            });
            ViewBag.Members = members.Items;

            var copies = await bookCopyService.SearchAsync(new BookCopyFilterInput
            {
                CopyStatus = "Available",
                Page = 1,
                PageSize = 100
            });
            ViewBag.AvailableCopies = copies.Items
                .Where(c => c.CopyCondition != "Damaged")
                .ToList();
        }
    }
}
