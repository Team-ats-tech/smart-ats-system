using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.ViewModel;
using Smart_ATS.BLL.ViewModel.Pages;
using Smart_ATS.DAL.Enums;

namespace Smart_ATS.PL.Controllers;

[Authorize(Roles = "Recruiter")]
public sealed class ApplicationsController : Controller
{
    private readonly IApplicationService _applicationService;
    private readonly IJobService _jobService;

    public ApplicationsController(IApplicationService applicationService, IJobService jobService)
    {
        _applicationService = applicationService;
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var application = await _applicationService.GetDetailsAsync(id);
        if (application is null)
            return NotFound();

        var recruiterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (application.Job.RecruiterId != recruiterId)
            return Forbid();

        var report = string.IsNullOrWhiteSpace(application.MatchReport)
            ? null
            : JsonSerializer.Deserialize<Smart_ATS.Core.Models.MatchResult>(application.MatchReport);
        return View(new ApplicationDetailsPageViewModel { Application = application, MatchResult = report });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStage(int id, ApplicationStage newStage, string? rejectionReason)
    {
        if (!await OwnsApplicationAsync(id))
            return NotFound();

        try
        {
            await _applicationService.ChangeStageAsync(id, newStage, User.FindFirstValue(ClaimTypes.NameIdentifier), rejectionReason);
            TempData["Success"] = "Application status updated.";
        }
        catch (InvalidOperationException exception)
        {
            TempData["Error"] = exception.Message;
        }
        catch (ArgumentException exception)
        {
            TempData["Error"] = exception.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ScheduleInterview(int id, DateTime interviewDate, InterviewMode mode, string locationOrLink)
    {
        if (!await OwnsApplicationAsync(id))
            return NotFound();

        try
        {
            await _applicationService.SetInterviewAsync(id, interviewDate, mode, locationOrLink);
            TempData["Success"] = "Interview scheduled.";
        }
        catch (ArgumentException exception)
        {
            TempData["Error"] = exception.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(int id, string text)
    {
        if (!await OwnsApplicationAsync(id))
            return NotFound();

        try
        {
            await _applicationService.AddNoteAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier)!, text);
            TempData["Success"] = "Note added.";
        }
        catch (ArgumentException exception)
        {
            TempData["Error"] = exception.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<bool> OwnsApplicationAsync(int applicationId)
    {
        var application = await _applicationService.GetDetailsAsync(applicationId);
        if (application is null)
            return false;
        var recruiterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return application.Job.RecruiterId == recruiterId;
    }
}
