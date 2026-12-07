using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class LanguageController(LanguageService service) : Controller
    {
        // GET: /Language
        public async Task<IActionResult> Index(string? keyword)
        {
            var languages = await service.ListAsync();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                languages = languages.Where(l =>
                    (l.LanguageCode != null &&
                     l.LanguageCode.Contains(
                         keyword,
                         StringComparison.OrdinalIgnoreCase
                     ))
                    ||
                    (l.LanguageName != null &&
                     l.LanguageName.Contains(
                         keyword,
                         StringComparison.OrdinalIgnoreCase
                     ))
                );
            }

            ViewBag.Keyword = keyword;

            return View(languages);
        }

        // GET: /Language/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Language { IsActive = true });
        }

        // POST: /Language/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Language entity)
        {
            try
            {
                await service.AddAsync(entity);
                TempData["SuccessMessage"] = "Thêm ngôn ngữ thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /Language/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0) return BadRequest("LanguageId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Language/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Language entity)
        {
            try
            {
                await service.UpdateAsync(entity);
                TempData["SuccessMessage"] = "Cập nhật ngôn ngữ thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /Language/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("LanguageId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Language/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int LanguageId)
        {
            try
            {
                await service.DeleteAsync(LanguageId);
                TempData["SuccessMessage"] = "Xóa ngôn ngữ thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
