using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface ICandidateCvRepository : IGenericRepository<CandidateCv>
    {
        Task<IEnumerable<CandidateCv>> GetForCandidateAsync(string candidateId);
        Task<CandidateCv?> GetDefaultAsync(string candidateId);
        Task<CandidateCv?> GetWithSkillsAsync(int cvId);

        /// <summary>Unsets any other default CV for this candidate before a new one is marked default (FR-CV-07).</summary>
        Task ClearDefaultAsync(string candidateId);
    }
}
