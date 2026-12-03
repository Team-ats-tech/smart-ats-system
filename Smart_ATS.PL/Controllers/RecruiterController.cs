using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.ViewModel;
using Smart_ATS.BLL.ViewModel.Cards;
using Smart_ATS.BLL.ViewModel.Dashboards;
using Smart_ATS.BLL.ViewModel.Forms;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.PL.Controllers { 

[Authorize(Roles = "Recruiter")]
public sealed class RecruiterController : Controller
{
    private readonly IJobService _jobService;
    private readonly IApplicationService _applicationService;
    private readonly ISkillRepository _skillRepository;

    public RecruiterController(IJobService jobService, IApplicationService applicationService, ISkillRepository skillRepository)
    {
        _jobService = jobService;
        _applicationService = applicationService;
        _skillRepository = skillRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var recruiterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var jobs = await _jobService.GetByRecruiterAsync(recruiterId);
        var items = new List<RecruiterJobCardViewModel>();
        foreach (var job in jobs)
        {
            var applications = await _applicationService.GetForJobAsync(job.Id);
            items.Add(new RecruiterJobCardViewModel
            {
                Id = job.Id,
                Title = job.Title,
                Location = job.Location,
                Status = job.Status,
                ClosingDate = job.ClosingDate,
                Applicants = applications.Count(),
                Candidates = applications.Select(application => new RecruiterApplicationCardViewModel
                {
                    Id = application.Id,
                    CandidateName = application.Candidate.FullName,
                    Status = application.Status,
                    MatchScore = application.MatchScore,
                    SubmittedAt = application.SubmittedAt
                }).ToArray()
            });
        }
        return View(new RecruiterDashboardViewModel { Jobs = items });
    }

    [HttpGet]
    public async Task<IActionResult> CreateJob()
    {
        var model = new JobFormViewModel();
        await PopulateSkillsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateJob(JobFormViewModel model)
    {
        ValidateJobForm(model);
        await ValidateSkillSelectionAsync(model);
        if (!ModelState.IsValid)
        {
            await PopulateSkillsAsync(model);
            return View(model);
        }

        var job = MapJob(model, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _jobService.CreateAsync(job, job.RecruiterId);
        TempData["Success"] = model.Publish ? "Job published." : "Draft saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditJob(int id)
    {
        var recruiterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var job = await _jobService.GetWithSkillsAsync(id);
        if (job is null)
            return NotFound();
        if (job.RecruiterId != recruiterId)
            return Forbid();

        var model = new JobFormViewModel
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Location = job.Location,
            EmploymentType = job.EmploymentType,
            MinYearsExperience = job.MinYearsExperience,
            MinEducationLevel = job.MinEducationLevel,
            ClosingDate = job.ClosingDate,
            WeightRequired = job.WeightRequired,
            WeightPreferred = job.WeightPreferred,
            WeightExperience = job.WeightExperience,
            WeightEducation = job.WeightEducation,
            Status = job.Status,
            Publish = job.Status == JobStatus.Open,
            RequiredSkillIds = job.JobSkills.Where(skill => skill.Type == SkillType.Required).Select(skill => skill.SkillId).ToList(),
            PreferredSkillIds = job.JobSkills.Where(skill => skill.Type == SkillType.Preferred).Select(skill => skill.SkillId).ToList()
        };
        await PopulateSkillsAsync(model);
        return View("CreateJob", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditJob(int id, JobFormViewModel model)
    {
        if (model.Id != id)
            return BadRequest();
        ValidateJobForm(model);
        await ValidateSkillSelectionAsync(model);
        if (!ModelState.IsValid)
        {
            await PopulateSkillsAsync(model);
            return View("CreateJob", model);
        }

        var job = MapJob(model, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        job.Id = id;
        await _jobService.UpdateAsync(job, job.RecruiterId);
        TempData["Success"] = "Job updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CloseJob(int id)
    {
        try
        {
            await _jobService.CloseAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            TempData["Success"] = "Job closed.";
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

    private static Job MapJob(JobFormViewModel model, string recruiterId) => new()
    {
        Id = model.Id ?? 0,
        RecruiterId = recruiterId,
        Title = model.Title,
        Description = model.Description,
        Location = model.Location,
        EmploymentType = model.EmploymentType,
        MinYearsExperience = model.MinYearsExperience,
        MinEducationLevel = model.MinEducationLevel,
        ClosingDate = model.ClosingDate,
        Status = model.Publish ? JobStatus.Open : JobStatus.Draft,
        WeightRequired = model.WeightRequired,
        WeightPreferred = model.WeightPreferred,
        WeightExperience = model.WeightExperience,
        WeightEducation = model.WeightEducation,
        JobSkills = model.RequiredSkillIds.Select(skillId => new JobSkill { SkillId = skillId, Type = SkillType.Required })
            .Concat(model.PreferredSkillIds.Select(skillId => new JobSkill { SkillId = skillId, Type = SkillType.Preferred }))
            .ToList()
    };

    private void ValidateJobForm(JobFormViewModel model)
    {
        if ((long)model.WeightRequired + model.WeightPreferred + model.WeightExperience + model.WeightEducation != 100)
            ModelState.AddModelError(string.Empty, "Matching weights must total 100%.");
        if (model.ClosingDate.Date <= DateTime.UtcNow.Date)
            ModelState.AddModelError(nameof(model.ClosingDate), "The closing date must be in the future.");
        if (!Enum.IsDefined(model.EmploymentType) || !Enum.IsDefined(model.MinEducationLevel))
            ModelState.AddModelError(string.Empty, "Select valid employment and education options.");
    }

    private async Task ValidateSkillSelectionAsync(JobFormViewModel model)
    {
        if (model.RequiredSkillIds.Intersect(model.PreferredSkillIds).Any())
            ModelState.AddModelError(string.Empty, "A skill cannot be both required and preferred.");

        foreach (var skillId in model.RequiredSkillIds.Concat(model.PreferredSkillIds).Distinct())
        {
            var skill = await _skillRepository.GetByIdAsync(skillId);
            if (skill is null || !skill.IsActive)
                ModelState.AddModelError(string.Empty, "One or more selected skills are unavailable.");
        }
    }

    private async Task PopulateSkillsAsync(JobFormViewModel model)
    {
        var skills = await _skillRepository.GetActiveAsync();
        model.AvailableSkills = skills.Select(skill => new SkillOptionViewModel
        {
            Id = skill.Id,
            Name = skill.Name,
            Category = skill.Category
        }).ToArray();
    }
}
    }