using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.Constants;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.WebApp.Controllers
{
    [Authorize(Roles = WebUserRoles.EMPLOYEEROLE_ROLE_ADMIN)]
    public class EmployeeController(EmployeeService employeeService) : Controller
    {
        private static readonly string[] Roles =
        {
            Constant.EMPLOYEEROLE_ROLE_ADMIN,
            Constant.EMPLOYEEROLE_ROLE_EMPLOYEE
        };

        private async Task LoadRolesAsync()
        {
            ViewBag.Roles = Roles;
        }

        public async Task<IActionResult> Index(
            string? keyword,
            string? role,
            bool? isWorking,
            int page = 1,
            int pageSize = 10)
        {
            var filter = new EmployeeFilterInput
            {
                Keyword = keyword,
                Role = role,
                IsWorking = isWorking,
                Page = page,
                PageSize = pageSize
            };

            var result = await employeeService.SearchAsync(filter);

            ViewBag.Keyword = keyword;
            ViewBag.Role = role;
            ViewBag.IsWorking = isWorking;
            ViewBag.PageSize = pageSize;
            ViewBag.Roles = Roles;

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadRolesAsync();

            return View(new EmployeeInput
            {
                IsWorking = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeInput input)
        {
            try
            {
                await employeeService.AddAsync(input);

                TempData["SuccessMessage"] = "Thêm nhân viên thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.Remove(nameof(input.Password));
                ModelState.Remove(nameof(input.ConfirmPassword));

                input.Password = null;
                input.ConfirmPassword = null;

                await LoadRolesAsync();
                ViewBag.Error = ex.Message;

                return View(input);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await employeeService.GetAsync(id);

            if (employee == null)
                return NotFound();

            await LoadRolesAsync();

            var input = new EmployeeInput
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                Email = employee.Email,
                Phone = employee.Phone,
                Address = employee.Address,
                IsWorking = employee.IsWorking,
                Roles = employee.Roles
            };

            return View(input);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeInput input)
        {
            try
            {
                await employeeService.UpdateAsync(input);

                TempData["SuccessMessage"] = "Cập nhật nhân viên thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await LoadRolesAsync();
                ViewBag.Error = ex.Message;

                return View(input);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var info = await employeeService.GetDeleteInfoAsync(id);

            if (info == null)
                return NotFound();

            return View(info);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int employeeId)
        {
            try
            {
                await employeeService.DeleteAsync(employeeId);

                TempData["SuccessMessage"] = "Xóa nhân viên thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}