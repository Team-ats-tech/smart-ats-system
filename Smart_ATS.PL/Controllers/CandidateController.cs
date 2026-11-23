using Microsoft.AspNetCore.Mvc;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.PL.Controllers
{
    public class CandidateController : Controller
    {

        private readonly ICadidateProfileRepo _candidateProfileRepo;
        public CandidateController(ICadidateProfileRepo candidateProfileRepo)
        {
            _candidateProfileRepo = candidateProfileRepo;
        }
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
