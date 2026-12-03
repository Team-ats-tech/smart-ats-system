using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.ViewModel;
using Smart_ATS.BLL.ViewModel.Cards;
using Smart_ATS.BLL.ViewModel.Pages;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.PL.Controllers
{

    public sealed class HomeController : Controller
    {
        private readonly IJobService _jobService;

        public HomeController(IJobService jobService) => _jobService = jobService;

        public async Task<IActionResult> Index(string? search)
        {
            var jobs = await _jobService.GetOpenJobsAsync();
            var filtered = jobs
                .Where(job => string.IsNullOrWhiteSpace(search)
                    || job.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || job.Location.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || job.JobSkills.Any(skill => skill.Skill.Name.Contains(search, StringComparison.OrdinalIgnoreCase)))
                .Select(job => new JobCardViewModel
                {
                    Id = job.Id,
                    Title = job.Title,
                    Location = job.Location,
                    EmploymentType = job.EmploymentType,
                    MinYearsExperience = job.MinYearsExperience,
                    ClosingDate = job.ClosingDate,
                    Skills = job.JobSkills.Select(skill => skill.Skill.Name).Distinct().Take(5).ToArray()
                })
                .ToArray();

            return View(new JobsPageViewModel { Jobs = filtered, Search = search });
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}