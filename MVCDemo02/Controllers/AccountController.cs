using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVCDemo03.Entities.Identity;
using MVCDemo03.ViewModels.Account;

namespace MVCDemo03.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser>userManager,SignInManager<ApplicationUser>signInManager)
        {
          _userManager = userManager;
            _signInManager = signInManager;
        }
        #region Login
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost , ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if(!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
                if(result.Succeeded)
                    return RedirectToAction("Index", "Home");

                if(result.IsNotAllowed)
                {
                    ModelState.AddModelError("", "Account locaked , Try again later");
                    return View(model);
                }

            }
            ModelState.AddModelError("", "Invalid email or password");
            return View(model);
        }
        #endregion

        #region Logout
        [HttpPost , Authorize ,ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
           return RedirectToAction(nameof(Login));
        }
        #endregion

        #region AccessDenied
        [HttpGet]
        public IActionResult AccessDenied() => View();
        #endregion

        #region Forget Password
        [HttpGet]
        public IActionResult ForgetPassword() => View();

        [HttpPost , ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model , CancellationToken ct =default)
        {
            if(!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var resetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token },Request.Scheme);
            }
            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet]
        public IActionResult CheckYourInbox() => View();

        #endregion
    }
}
