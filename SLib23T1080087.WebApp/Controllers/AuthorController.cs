using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Entities;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize]
    public class AuthorController(AuthorService authorService) : Controller
    {
        // ==================== INDEX ====================

        // GET: /Author
        // Hiển thị danh sách tác giả
        public async Task<IActionResult> Index(string? keyword)
        {
            var authors = await authorService.ListAsync();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                authors = authors.Where(a =>
                    a.AuthorName != null &&
                    a.AuthorName.Contains(
                        keyword.Trim(),
                        StringComparison.OrdinalIgnoreCase
                    )
                );
            }

            ViewBag.Keyword = keyword;

            return View(authors);
        }

        // ==================== ADD ====================

        // GET: /Author/Add
        // Hiển thị form thêm tác giả
        [HttpGet]
        public IActionResult Create()
        {
            var author = new Author
            {
                IsActive = true
            };

            return View(author);
        }

        // POST: /Author/Add
        // Xử lý thêm tác giả
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author author)
        {
            try
            {
                await authorService.AddAsync(author);

                TempData["SuccessMessage"] = "Thêm tác giả thành công!";
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(author);
            }
        }

        // ==================== EDIT ====================

        // GET: /Author/Edit/5
        // Hiển thị thông tin tác giả cần chỉnh sửa
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest("AuthorId không hợp lệ.");
            }

            try
            {
                var author = await authorService.GetAsync(id);
                return View(author);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Author/Edit
        // Xử lý cập nhật tác giả
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Author author)
        {
            try
            {
                await authorService.UpdateAsync(author);

                TempData["SuccessMessage"] = "Cập nhật tác giả thành công!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Lỗi dữ liệu");
                return View(author);
            }
        }

        // ==================== DELETE ====================

        // GET: /Author/Delete/5
        // Hiển thị trang xác nhận xóa tác giả
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("AuthorId không hợp lệ.");
            }

            try
            {
                var author = await authorService.GetAsync(id);
                return View(author);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Author/Delete
        // Xử lý xóa tác giả
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int AuthorId)
        {
            try
            {
                await authorService.DeleteAsync(AuthorId);

                TempData["SuccessMessage"] = "Xóa tác giả thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}