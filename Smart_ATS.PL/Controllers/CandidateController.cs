using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.ViewModel;
using Smart_ATS.BLL.ViewModel.Cards;
using Smart_ATS.BLL.ViewModel.Dashboards;
using Smart_ATS.Core.Parsing;

namespace Smart_ATS.PL.Controllers
{

    [Authorize(Roles = "Candidate")]
    public sealed class CandidateController : Controller
    {
        private readonly ICandidateCvService _candidateCvService;
        private readonly IApplicationService _applicationService;

        public CandidateController(ICandidateCvService candidateCvService, IApplicationService applicationService)
        {
            _candidateCvService = candidateCvService;
            _applicationService = applicationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? tab)
        {
            var candidateId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var cvs = await _candidateCvService.GetForCandidateAsync(candidateId);
            var applications = await _applicationService.GetForCandidateAsync(candidateId);
            var model = new CandidateDashboardViewModel
            {
                FullName = User.Identity?.Name ?? "Candidate",
                Cvs = cvs.Select(cv => new CandidateCvCardViewModel
                {
                    Id = cv.Id,
                    OriginalFileName = cv.OriginalFileName,
                    ParsedYears = cv.ParsedYears,
                    EducationLevel = cv.ParsedEducationLevel,
                    IsDefault = cv.IsDefault,
                    UploadedAt = cv.UploadedAt
                }).ToArray(),
                Applications = applications.Select(application => new ApplicationCardViewModel
                {
                    Id = application.Id,
                    JobId = application.JobId,
                    JobTitle = application.Job.Title,
                    Status = application.Status,
                    MatchScore = application.MatchScore,
                    SubmittedAt = application.SubmittedAt
                }).ToArray()
            };
            ViewBag.ActiveTab = tab == "applications" ? "applications" : "cvs";
            return View("Index", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadCv(IFormFile? file, bool makeDefault)
        {
            if (file is null || file.Length == 0)
            {
                TempData["Error"] = "Choose a PDF or DOCX CV to upload.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await using var stream = file.OpenReadStream();
                await _candidateCvService.UploadAsync(
                    stream,
                    file.FileName,
                    file.ContentType,
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                    makeDefault);
                TempData["Success"] = "Your CV was uploaded and analyzed.";
            }
            catch (ArgumentException exception)
            {
                TempData["Error"] = exception.Message;
            }
            catch (CvParsingException exception)
            {
                TempData["Error"] = exception.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefaultCv(int id)
        {
            try
            {
                await _candidateCvService.SetDefaultAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                TempData["Success"] = "Default CV updated.";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}