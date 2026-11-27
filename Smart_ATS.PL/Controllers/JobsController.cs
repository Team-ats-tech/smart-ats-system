using Microsoft.AspNetCore.Mvc;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.PL.Controllers
{
    public class JobsController : Controller
    {
        private readonly IJobRepository _jobSkillRepo;
        public JobsController(IJobRepository jobSkillRepo)
        {
            _jobSkillRepo = jobSkillRepo;
        }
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
