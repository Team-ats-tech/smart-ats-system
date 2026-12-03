using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.ViewModel;
using Smart_ATS.DAL.Enums;
using Smart_ATS.BLL.ViewModel.Pages;

namespace Smart_ATS.PL.Controllers
{

    public sealed class JobsController : Controller
    {
        private readonly IJobService _jobService;
        private readonly IApplicationService _applicationService;
        private readonly ICandidateCvService _candidateCvService;
        private readonly IMatchResultService _matchResultService;

        public JobsController(
            IJobService jobService,
            IApplicationService applicationService,
            ICandidateCvService candidateCvService,
            IMatchResultService matchResultService)
        {
            _jobService = jobService;
            _applicationService = applicationService;
            _candidateCvService = candidateCvService;
            _matchResultService = matchResultService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var job = await _jobService.GetWithSkillsAsync(id);
            if (job is null)
                return NotFound();

            var applications = await _applicationService.GetForJobAsync(id);
            return View(new JobDetailsPageViewModel
            {
                Job = job,
                RequiredSkills = job.JobSkills.Where(skill => skill.Type == SkillType.Required).Select(skill => skill.Skill.Name).ToArray(),
                PreferredSkills = job.JobSkills.Where(skill => skill.Type == SkillType.Preferred).Select(skill => skill.Skill.Name).ToArray(),
                ApplicantCount = applications.Count()
            });
        }

        [HttpGet]
        public async Task<IActionResult> MatchPreview(int id)
        {
            var job = await _jobService.GetWithSkillsAsync(id);
            if (job is null)
                return NotFound();

            var candidateId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cvs = candidateId is null ? Array.Empty<Smart_ATS.DAL.Entities.CandidateCv>() : (await _candidateCvService.GetForCandidateAsync(candidateId)).ToArray();
            var defaultCv = cvs.FirstOrDefault(cv => cv.IsDefault) ?? cvs.FirstOrDefault();
            var result = User.IsInRole("Candidate") && defaultCv is not null
                ? await _matchResultService.CalculateAsync(job.Id, defaultCv.Id, candidateId!)
                : null;

            return View(new MatchPreviewPageViewModel { Job = job, Result = result, HasCandidateCv = defaultCv is not null });
        }

        [Authorize(Roles = "Candidate")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int id)
        {
            var candidateId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var cvs = await _candidateCvService.GetForCandidateAsync(candidateId);
            var cv = cvs.FirstOrDefault(item => item.IsDefault) ?? cvs.FirstOrDefault();
            if (cv is null)
            {
                TempData["Error"] = "Upload a CV before applying for a job.";
                return RedirectToAction("Index", "Candidate");
            }

            try
            {
                await _applicationService.SubmitAsync(id, candidateId, cv.Id);
                TempData["Success"] = "Your application was submitted.";
                return RedirectToAction("Index", "Candidate", new { tab = "applications" });
            }
            catch (InvalidOperationException exception)
            {
                TempData["Error"] = exception.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }
    }
}