using Smart_ATS.DAL.Entities;

namespace Smart_ATS.BLL.Services.Interfaces
{

    public interface IJobService
    {
        Task<IEnumerable<Job>> GetOpenJobsAsync();
        Task<IEnumerable<Job>> GetByRecruiterAsync(string recruiterId);
        Task<Job?> GetWithSkillsAsync(int jobId);
        Task<Job> CreateAsync(Job job, string recruiterId);
        Task<Job> UpdateAsync(Job job, string recruiterId);
        Task CloseAsync(int jobId, string recruiterId);
    }
}