using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class LocationController(LocationService service) : Controller
    {
        // GET: /Location
        public async Task<IActionResult> Index(string? keyword)
        {
            var locations = await service.ListAsync();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                locations = locations.Where(l =>
                    (l.LocationCode != null &&
                     l.LocationCode.Contains(
                         keyword,
                         StringComparison.OrdinalIgnoreCase
                     ))
                    ||
                    (l.LocationName != null &&
                     l.LocationName.Contains(
                         keyword,
                         StringComparison.OrdinalIgnoreCase
                     ))
                );
            }

            ViewBag.Keyword = keyword;

            return View(locations);
        }

        // GET: /Location/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Location { IsActive = true });
        }

        // POST: /Location/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Location entity)
        {
            try
            {
                await service.AddAsync(entity);
                TempData["SuccessMessage"] = "Thêm vị trí lưu trữ thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /Location/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0) return BadRequest("LocationId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Location/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Location entity)
        {
            try
            {
                await service.UpdateAsync(entity);
                TempData["SuccessMessage"] = "Cập nhật vị trí lưu trữ thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /Location/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("LocationId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Location/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int LocationId)
        {
            try
            {
                await service.DeleteAsync(LocationId);
                TempData["SuccessMessage"] = "Xóa vị trí lưu trữ thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
