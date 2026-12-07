using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.Models.InputModels;

namespace SLib23T1080087.WebApp.Controllers
{
    public class AccountController(AccountService accountService)
        : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;

            return View(new LoginInput());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginInput input,
            string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            var employee = await accountService.LoginAsync(input);

            if (employee == null)
            {
                ViewBag.Error = "Email hoặc mật khẩu không chính xác, hoặc tài khoản đã ngừng hoạt động.";
                return View(input);
            }

            // Chuyển EmployeeLoginDTO thành WebUserData
            var userData = new WebUserData
            {
                UserId = employee.EmployeeId.ToString(),
                UserName = employee.UserName,
                DisplayName = employee.DisplayName,
                Email = employee.Email,
                Roles = employee.Roles
            };

            // Tạo ClaimsPrincipal
            var principal = userData.CreatePrincipal();

            // Cấu hình Cookie
            var properties = new AuthenticationProperties
            {
                IsPersistent = input.RememberMe,
                ExpiresUtc = input.RememberMe
                    ? DateTimeOffset.UtcNow.AddDays(7)
                    : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties
            );

            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}