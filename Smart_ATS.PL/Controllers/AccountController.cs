//using Smart_ATS.DAL.Models;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Components.Forms;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Smart_ATS.BLL.ViewModel;
//using System.Threading.Tasks;

//namespace EcommerceMVC.PL.Controllers
//{
//    public class AccountController : Controller
//    {
//        private readonly UserManager<ApplicationUser> userManager;
//        private readonly SignInManager<ApplicationUser> signInManager;
//        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
//        {
//            this.userManager = userManager;
//            this.signInManager = signInManager;
//        }
//        [HttpGet]
//        public IActionResult Login()
//        {
//            return View();
//        }
//        [HttpPost]
//        public async Task<IActionResult> Login(LoginViewModel model)
//        {
//            if (!ModelState.IsValid) return View(model);
//            var user = await userManager.FindByEmailAsync(model.Email);
//            if (user != null)
//            {
//                var res = await signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
//                if (res.Succeeded)
//                {
//                    return RedirectToAction("Index", "Home");
//                }
//            }
//            ModelState.AddModelError(string.Empty, "Invalid Email Or Password");
//            return View(model);
//        }
//        [HttpGet]
//        public IActionResult Register()
//        {
//            return View();
//        }
//        [HttpPost]
//        public async Task<IActionResult> Register(RegisterViewModel model) // Create User --> Model ??
//        {
//            if (ModelState.IsValid)
//            {
//                var user = new ApplicationUser()
//                {
//                    Fname = model.Fname,
//                    Lname = model.Lname,
//                    Email = model.Email,
//                    UserName = model.Username,
//                    Address = model.Address,
//                    PhoneNumber = model.Phone
//                };
//                var res = await userManager.CreateAsync(user, model.Password);
//                if (res.Succeeded)
//                {
//                    //redirect to Login
//                    //// login () ---> Home Page 
//                    await signInManager.SignInAsync(user, false);
//                    return RedirectToAction("Index", "Home");
//                }
//                foreach (var item in res.Errors)
//                {
//                    ModelState.AddModelError(string.Empty, item.Description);
//                }
//            }
//            return View(model);
//        }
//        [HttpPost]
//        public async Task<IActionResult> LogOut()
//        {
//            await signInManager.SignOutAsync();
//            return RedirectToAction("Login");
//        }
//        [HttpGet]
//        public IActionResult AccessDenied()
//        {
//            return View();
//        }
//    }
//}
