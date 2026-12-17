using EvaHelp.Services;
using EvaHelp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EvaHelp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IRegistrationService _registrationService;
        private readonly IPasswordService _passwordService;

        public AccountController(
            IAuthService authService,
            IRegistrationService registrationService,
            IPasswordService passwordService)
        {
            _authService = authService;
            _registrationService = registrationService;
            _passwordService = passwordService;
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _authService.LoginAsync(model);
            if (result.Succeeded)
                return RedirectToAction("Index", "FoodInventory");

            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }

        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _registrationService.RegisterAsync(model);
            if (result.Succeeded)
                return RedirectToAction("Login", "Account");

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        public IActionResult VerifyEmail() => View();

        [HttpPost]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (!await _passwordService.EmailExistsAsync(model.Email))
            {
                ModelState.AddModelError("", "Email not found.");
                return View(model);
            }

            return RedirectToAction("ChangePassword", "Account", new { username = model.Email });
        }

        public IActionResult ChangePassword(string username)
        {
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("VerifyEmail", "Account");

            return View(new ChangePasswordViewModel { Email = username });
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Something went wrong. try again.");
                return View(model);
            }

            var result = await _passwordService.ChangePasswordAsync(model);
            if (result.Succeeded)
                return RedirectToAction("Login", "Account");

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("Login", "Account");
        }
    }
}