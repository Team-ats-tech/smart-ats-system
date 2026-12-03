using Smart_ATS.DAL.Entities;

namespace Smart_ATS.BLL.Services.Interfaces
{

    public interface ICandidateCvService
    {
        Task<IReadOnlyCollection<CandidateCv>> GetForCandidateAsync(string candidateId);
        Task<CandidateCv> UploadAsync(Stream fileStream, string fileName, string contentType, string candidateId, bool makeDefault);
        Task SetDefaultAsync(int cvId, string candidateId);
    }
}