using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_ATS.BLL.ViewModel;
using Smart_ATS.BLL.ViewModel.Cards;
using Smart_ATS.BLL.ViewModel.Dashboards;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.PL.Controllers
{

    [Authorize(Roles = "Admin")]
    public sealed class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISkillRepository _skillRepository;

        public AdminController(UserManager<ApplicationUser> userManager, ISkillRepository skillRepository)
        {
            _userManager = userManager;
            _skillRepository = skillRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var pendingRecruiters = await _userManager.Users
                .Where(user => user.Role == UserRole.Recruiter && user.ApprovalStatus == ApprovalStatus.Pending)
                .OrderBy(user => user.CreatedAt)
                .Select(user => new AdminUserCardViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    CompanyName = user.CompanyName,
                    CreatedAt = user.CreatedAt
                })
                .ToListAsync();
            var skills = await _skillRepository.GetActiveAsync();
            return View(new AdminDashboardViewModel { PendingRecruiters = pendingRecruiters, Skills = skills.ToArray() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRecruiter(string id)
        {
            var recruiter = await FindRecruiterAsync(id);
            if (recruiter is null)
                return NotFound();

            recruiter.ApprovalStatus = ApprovalStatus.Approved;
            var result = await _userManager.UpdateAsync(recruiter);
            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(error => error.Description));
                return RedirectToAction(nameof(Index));
            }
            TempData["Success"] = "Recruiter approved.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRecruiter(string id)
        {
            var recruiter = await FindRecruiterAsync(id);
            if (recruiter is null)
                return NotFound();

            recruiter.ApprovalStatus = ApprovalStatus.Rejected;
            recruiter.IsActive = false;
            var result = await _userManager.UpdateAsync(recruiter);
            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(error => error.Description));
                return RedirectToAction(nameof(Index));
            }
            TempData["Success"] = "Recruiter request rejected.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSkill(AddSkillViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Enter a valid skill name and category.";
                return RedirectToAction(nameof(Index));
            }

            if (await _skillRepository.FindByNameOrAliasAsync(model.Name.Trim()) is not null)
            {
                TempData["Error"] = "A skill with that name already exists.";
                return RedirectToAction(nameof(Index));
            }

            await _skillRepository.Addasync(new Skill
            {
                Name = model.Name.Trim(),
                Category = model.Category.Trim(),
                IsActive = true
            });
            TempData["Success"] = "Skill added to the dictionary.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<ApplicationUser?> FindRecruiterAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;
            var user = await _userManager.FindByIdAsync(id);
            return user?.Role == UserRole.Recruiter ? user : null;
        }
    }
}