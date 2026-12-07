using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Entities;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class MemberController(
        MemberService memberService,
        MemberTypeService memberTypeService) : Controller
    {
        // Danh sách, tìm kiếm, lọc, phân trang
        public async Task<IActionResult> Index(
            string? keyword,
            int? memberTypeId,
            string? memberStatus,
            int page = 1,
            int pageSize = 10)
        {
            var filter = new MemberFilterInput
            {
                Keyword = keyword,
                MemberTypeId = memberTypeId,
                MemberStatus = memberStatus,
                Page = page,
                PageSize = pageSize
            };

            var result = await memberService.SearchAsync(filter);

            ViewBag.Keyword = keyword;
            ViewBag.MemberTypeId = memberTypeId;
            ViewBag.MemberStatus = memberStatus;
            ViewBag.MemberTypes = (await memberTypeService.ListAsync())
                .Where(x => x.IsActive);

            return View(result);
        }

        // Hiển thị form thêm
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadMemberTypesAsync();

            return View(new Member
            {
                RegisteredAt = DateTime.Now,
                MemberStatus = "Active"
            });
        }

        // Xử lý thêm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Member member)
        {
            try
            {
                await memberService.AddAsync(member);

                TempData["SuccessMessage"] = "Thêm độc giả thành công!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadMemberTypesAsync();

                return View(member);
            }
        }

        // Hiển thị form sửa
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var member = await memberService.GetAsync(id);

                await LoadMemberTypesAsync();

                return View(member);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        // Xử lý cập nhật thông tin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Member member)
        {
            try
            {
                await memberService.UpdateInfoAsync(member);

                TempData["SuccessMessage"] = "Cập nhật thông tin độc giả thành công!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadMemberTypesAsync();

                return View(member);
            }
        }

        // Khóa / mở khóa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try
            {
                await memberService.ToggleStatusAsync(id);

                TempData["SuccessMessage"] =
                    "Cập nhật trạng thái độc giả thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // Hiển thị form gia hạn
        [HttpGet]
        public async Task<IActionResult> Renew(int id)
        {
            try
            {
                var member = await memberService.GetAsync(id);

                ViewBag.MemberName = member.FullName;
                ViewBag.MemberCode = member.MemberCode;
                ViewBag.CurrentExpiredAt = member.ExpiredAt;

                return View(new MemberRenewInput
                {
                    MemberId = member.MemberId,
                    NewExpiredAt = member.ExpiredAt?.AddYears(1)
                        ?? DateTime.Today.AddYears(1)
                });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        // Xử lý gia hạn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(MemberRenewInput input)
        {
            try
            {
                await memberService.RenewCardAsync(
                    input.MemberId,
                    input.NewExpiredAt);

                TempData["SuccessMessage"] = "Gia hạn thẻ độc giả thành công!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                var member = await memberService.GetAsync(input.MemberId);

                ViewBag.MemberName = member.FullName;
                ViewBag.MemberCode = member.MemberCode;
                ViewBag.CurrentExpiredAt = member.ExpiredAt;

                return View(input);
            }
        }

        // Hiển thị xác nhận xóa
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                return View(await memberService.GetAsync(id));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        // Xử lý xóa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int memberId)
        {
            try
            {
                await memberService.DeleteAsync(memberId);

                TempData["SuccessMessage"] = "Xóa độc giả thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadMemberTypesAsync()
        {
            ViewBag.MemberTypes = (await memberTypeService.ListAsync())
                .Where(x => x.IsActive);
        }
    }
}