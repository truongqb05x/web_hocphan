using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class CategoryController(CategoryService service) : Controller
    {
        // GET: /Category
        public async Task<IActionResult> Index(string? keyword)
        {
            var categories = await service.ListAsync();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                categories = categories.Where(c =>
                    c.CategoryName != null &&
                    c.CategoryName.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                );
            }

            ViewBag.Keyword = keyword;

            return View(categories);
        }

        // GET: /Category/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Category { IsActive = true });
        }

        // POST: /Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category entity)
        {
            try
            {
                await service.AddAsync(entity);
                TempData["SuccessMessage"] = "Thêm thể loại thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /Category/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0) return BadRequest("CategoryId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Category/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category entity)
        {
            try
            {
                await service.UpdateAsync(entity);
                TempData["SuccessMessage"] = "Cập nhật thể loại thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /Category/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("CategoryId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Category/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int CategoryId)
        {
            try
            {
                await service.DeleteAsync(CategoryId);
                TempData["SuccessMessage"] = "Xóa thể loại thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
