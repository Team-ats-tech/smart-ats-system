using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;

namespace Smart_ATS.BLL.Services.Interfaces
{

    public interface IApplicationService
    {
        Task<Application?> GetDetailsAsync(int applicationId);
        Task<IEnumerable<Application>> GetForJobAsync(int jobId);
        Task<IEnumerable<Application>> GetForCandidateAsync(string candidateId);
        Task<Application> SubmitAsync(int jobId, string candidateId, int candidateCvId);
        Task ChangeStageAsync(int applicationId, ApplicationStage newStage, string? changedById, string? rejectionReason = null);
        Task AddNoteAsync(int applicationId, string authorId, string text);
        Task SetInterviewAsync(int applicationId, DateTime scheduledAt, InterviewMode mode, string locationOrLink);
    }
}