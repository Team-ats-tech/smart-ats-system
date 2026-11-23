using Microsoft.AspNetCore.Mvc;

namespace Smart_ATS.PL.Controllers
{
    public class RecruiterController : Controller
    {

        public IActionResult Index (int? Id)
        {
            if (Id.HasValue)
            {
                // Logic to retrieve recruiter details by Id
                return View("Details");
            }
            else
            {
                // Logic to retrieve a list of recruiters
                return View("List");
            }   
        }

        public IActionResult CreateJob()
        {
            // Logic to create a new job posting
            return View();
        }   

        public IActionResult EditJob(int id)
        {
            // Logic to edit an existing job posting by id
            return View();
        }

        public IActionResult CloseJob(int id)
        {
            // Logic to close a job posting by id
            return RedirectToAction("Index");
        }
    }
}
