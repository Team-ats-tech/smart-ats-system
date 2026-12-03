using Smart_ATS.Core.Models;

namespace Smart_ATS.BLL.Services.Interfaces
{

    public interface ICvParsingService
    {
        Task<ParsedCvDate> ParseAsync(Stream fileStream, string fileName);
    }
}