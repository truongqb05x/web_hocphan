using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class PublisherController(PublisherService service) : Controller
    {

        // GET: /Publisher
        // Hiển thị danh sách nhà xuất bản
        public async Task<IActionResult> Index(string? keyword)
        {
            var publishers = await service.ListAsync();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                publishers = publishers.Where(a =>
                    a.PublisherName != null &&
                    a.PublisherName.Contains(
                        keyword.Trim(),
                        StringComparison.OrdinalIgnoreCase
                    )
                );
            }

            ViewBag.Keyword = keyword;

            return View(publishers);
        }
        // GET: /Publisher/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Publisher { IsActive = true });
        }

        // POST: /Publisher/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Publisher entity)
        {
            try
            {
                await service.AddAsync(entity);
                TempData["SuccessMessage"] = "Thêm nhà xuất bản thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /Publisher/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0) return BadRequest("PublisherId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Publisher/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Publisher entity)
        {
            try
            {
                await service.UpdateAsync(entity);
                TempData["SuccessMessage"] = "Cập nhật nhà xuất bản thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(entity);
            }
        }

        // GET: /Publisher/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest("PublisherId không hợp lệ.");

            try
            {
                return View(await service.GetAsync(id));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Publisher/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int PublisherId)
        {
            try
            {
                await service.DeleteAsync(PublisherId);
                TempData["SuccessMessage"] = "Xóa nhà xuất bản thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
