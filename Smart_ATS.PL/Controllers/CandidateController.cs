using Microsoft.AspNetCore.Mvc;

namespace Smart_ATS.PL.Controllers
{
    public class CandidateController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult UploadCv()
        {
            return View();
        }   

    }
}
