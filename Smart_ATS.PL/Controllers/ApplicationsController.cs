using Microsoft.AspNetCore.Mvc;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.PL.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly IJobRepository _jobRepo;
        public ApplicationsController(IJobRepository jobRepo)
        {
            _jobRepo = jobRepo;
        }

        public IActionResult Details(int id)
        {
            // Logic to retrieve application details by id
            return View();
        }

        public IActionResult ChangeStage(int id, string newStage)
        {
            // Logic to change the stage of the application
            return RedirectToAction("Details", new { id });
        }  

        public IActionResult ScheduleInterview(int id, DateTime interviewDate)
        {
            // Logic to schedule an interview for the application
            return RedirectToAction("Details", new { id });
        }   

        public IActionResult AddNote(int id, string note)
        {
            // Logic to add a note to the application
            return RedirectToAction("Details", new { id });
        }   


    }
}
