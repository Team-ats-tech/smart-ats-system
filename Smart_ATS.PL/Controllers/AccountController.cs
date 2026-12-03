using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.ViewModel.Authentications;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;

namespace Smart_ATS.PL.Controllers
{

    public sealed class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null || !user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "The email or password is incorrect.");
                return View(model);
            }

            if (user.Role == UserRole.Recruiter && user.ApprovalStatus != ApprovalStatus.Approved)
            {
                ModelState.AddModelError(string.Empty, user.ApprovalStatus == ApprovalStatus.Pending
                    ? "Your recruiter account is waiting for administrator approval."
                    : "Your recruiter account has not been approved.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "The email or password is incorrect.");
                return View(model);
            }

            return !string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)
                ? LocalRedirect(model.ReturnUrl)
                : RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register() => View(new RegisterPageViewModel());

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterPageViewModel model)
        {
            if (model.IsRecruiter && string.IsNullOrWhiteSpace(model.CompanyName))
                ModelState.AddModelError(nameof(model.CompanyName), "Company name is required for recruiter accounts.");

            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = model.FullName.Trim(),
                CompanyName = model.IsRecruiter ? model.CompanyName!.Trim() : null,
                Role = model.IsRecruiter ? UserRole.Recruiter : UserRole.Candidate,
                ApprovalStatus = model.IsRecruiter ? ApprovalStatus.Pending : ApprovalStatus.Approved,
                ConsentAcceptedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            var roleName = model.IsRecruiter ? "Recruiter" : "Candidate";
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
                if (!roleResult.Succeeded)
                {
                    foreach (var error in roleResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                    await _userManager.DeleteAsync(user);
                    return View(model);
                }
            }

            var assignment = await _userManager.AddToRoleAsync(user, roleName);
            if (!assignment.Succeeded)
            {
                foreach (var error in assignment.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                await _userManager.DeleteAsync(user);
                return View(model);
            }

            if (model.IsRecruiter)
            {
                TempData["Success"] = "Your recruiter request was submitted and is waiting for administrator approval.";
                return RedirectToAction(nameof(Login));
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied() => View();
    }
}