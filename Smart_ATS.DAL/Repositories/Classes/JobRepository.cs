using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class JobRepository : GenericRepository<Job>, IJobRepository
    {
        public JobRepository(AppDBContext context) : base(context) { }

        public async Task<IEnumerable<Job>> GetOpenJobsAsync() =>
            await context.Jobs
                .Include(job => job.JobSkills)
                    .ThenInclude(jobSkill => jobSkill.Skill)
                .Where(job => job.Status == JobStatus.Open)
                .OrderByDescending(job => job.CreatedAt)
                .ToListAsync();

        public async Task<IEnumerable<Job>> GetByRecruiterAsync(string recruiterId) =>
            await context.Jobs
                .Where(j => j.RecruiterId == recruiterId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

        public async Task<Job?> GetWithSkillsAsync(int jobId) =>
            await context.Jobs
                .Include(j => j.JobSkills)
                    .ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(j => j.Id == jobId);

        public async Task<bool> IsOwnedByRecruiterAsync(int jobId, string recruiterId) =>
            await context.Jobs.AnyAsync(j => j.Id == jobId && j.RecruiterId == recruiterId);
    }
}

        