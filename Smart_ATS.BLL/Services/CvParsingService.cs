using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.Core.Models;
using Smart_ATS.Core.Parsing;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services
{

    public class CvParsingService : ICvParsingService
    {
        private readonly ICvParser _cvParser;
        private readonly ISkillRepository _skillRepository;

        public CvParsingService(ICvParser cvParser, ISkillRepository skillRepository)
        {
            _cvParser = cvParser;
            _skillRepository = skillRepository;
        }

        public async Task<ParsedCvDate> ParseAsync(Stream fileStream, string fileName)
        {
            ArgumentNullException.ThrowIfNull(fileStream);
            ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
            if (!fileStream.CanRead)
                throw new ArgumentException("The CV stream must be readable.", nameof(fileStream));

            var skills = await _skillRepository.GetActiveAsync();
            var dictionary = skills
                .Select(skill => new SkillDictionaryEntry
                {
                    CanonicalName = skill.Name,
                    Aliases = skill.Aliases.Select(alias => alias.Alias).ToArray()
                })
                .ToArray();

            return _cvParser.Parse(fileStream, fileName, dictionary);
        }
    }
}