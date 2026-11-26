using Microsoft.AspNetCore.Mvc;
using Smart_ATS.DAL.Entities;
using System.Diagnostics;

namespace Smart_ATS.PL.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (User.IsInRole("Recruiter"))
            {
                return RedirectToAction("Index", "Recruiter");
            }
            else if (User.IsInRole("Candidate"))
            {
                return RedirectToAction("Index", "Candidate");
            }
            return RedirectToAction("Login", "Account");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
