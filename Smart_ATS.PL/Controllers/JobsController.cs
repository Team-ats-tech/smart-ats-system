using Microsoft.AspNetCore.Mvc;

namespace Smart_ATS.PL.Controllers
{
    public class JobsController : Controller
    {
        public IActionResult Details(int id)
        {
            // Logic to retrieve job details by id
            return View();
        }   

        public IActionResult MatchPreview(int id)
        {
            // Logic to retrieve match preview for the job by id
            return View();
        }

        public IActionResult Apply(int id)
        {
            // Logic to apply for the job by id
            return RedirectToAction("Details", new { id });
        }

    }
}
