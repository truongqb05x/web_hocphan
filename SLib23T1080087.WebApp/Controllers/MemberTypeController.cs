using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class MemberTypeController(MemberTypeService service) : Controller
    {
        // GET: /MemberType
        public async Task<IActionResult> Index(string? keyword)
        {
            var memberTypes = await service.ListAsync();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                memberTypes = memberTypes.Where(m =>
                    m.TypeName != null &&
                    m.TypeName.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                );
            }

            ViewBag.Keyword = keyword;

            return View(memberTypes);
        }
        // GET: /MemberType/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new MemberType { IsActive = true, MaxActiveLoans = 3, LoanPeriodDays = 14, MaxRenewals = 0 });
        }

        // POST: /MemberType/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberType entity)
        {
            try
            {
                await service.AddAsync(entity);
                TempData["SuccessMessage"] = "Thêm loại độc giả thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /MemberType/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0) return BadRequest("MemberTypeId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /MemberType/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MemberType entity)
        {
            try
            {
                await service.UpdateAsync(entity);
                TempData["SuccessMessage"] = "Cập nhật loại độc giả thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /MemberType/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("MemberTypeId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /MemberType/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int MemberTypeId)
        {
            try
            {
                await service.DeleteAsync(MemberTypeId);
                TempData["SuccessMessage"] = "Xóa loại độc giả thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
