using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface ICandidateCvRepository : IGenericRepository<CandidateCv>
    {
        Task<IEnumerable<CandidateCv>> GetForCandidateAsync(string candidateId);
        Task<CandidateCv?> GetDefaultAsync(string candidateId);
        Task<CandidateCv?> GetWithSkillsAsync(int cvId);

        Task ClearDefaultAsync(string candidateId);
    }
}
