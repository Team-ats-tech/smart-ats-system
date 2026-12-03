using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface IJobRepository : IGenericRepository<Job>
    {
        Task<IEnumerable<Job>> GetOpenJobsAsync();

        // All jobs (any status) owned by one recruiter (FR-DASH-07 / FR-JOB-05)
        Task<IEnumerable<Job>> GetByRecruiterAsync(string recruiterId);

        // A job with its JobSkills -> eager loaded
        Task<Job?> GetWithSkillsAsync(int jobId);

        // True for recruiter owns this job — check before any edit/close (FR-JOB-05)
        Task<bool> IsOwnedByRecruiterAsync(int jobId, string recruiterId);

    }
}
