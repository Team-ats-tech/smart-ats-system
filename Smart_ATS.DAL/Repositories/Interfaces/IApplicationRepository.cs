using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface IApplicationRepository : IGenericRepository<Application>
    {
        Task<Application?> GetDetailsAsync(int applicationId);

        // recruiter dashboard for All applications for one job(FR-DASH-01)
        Task<IEnumerable<Application>> GetForJobAsync(int jobId);

        // All applications submitted by one candidate —> My applications (FR-CAND-07)
        Task<IEnumerable<Application>> GetForCandidateAsync(string candidateId);

        // BR-02 check before accepting a new application for this job/candidate pair
        Task<bool> ExistsAsync(int jobId, string candidateId);

        Task AddStatusHistoryAsync(ApplicationStatusHistory history);
        Task AddNoteAsync(RecruiterNote note);
        Task SetInterviewAsync(Interview interview);
    }
}
