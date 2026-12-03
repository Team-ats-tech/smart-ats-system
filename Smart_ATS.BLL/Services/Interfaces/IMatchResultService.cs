using Smart_ATS.Core.Models;

namespace Smart_ATS.BLL.Services.Interfaces
{

    public interface IMatchResultService
    {
        Task<MatchResult> CalculateAsync(int jobId, int candidateCvId, string candidateId);
    }
}