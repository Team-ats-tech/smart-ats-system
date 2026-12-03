using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.Core.Normalization;
using Smart_ATS.Core.Parsing;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.BLL.Services
{

    public class SkillExtractionService : ISkillExtractionService
    {
        public IReadOnlyCollection<string> ExtractSkills(string text, IEnumerable<Skill> knownSkills)
        {
            ArgumentNullException.ThrowIfNull(knownSkills);
            if (string.IsNullOrWhiteSpace(text))
                return Array.Empty<string>();

            var dictionary = knownSkills
                .Where(skill => skill.IsActive)
                .Select(skill => new SkillDictionaryEntry
                {
                    CanonicalName = skill.Name,
                    Aliases = skill.Aliases.Select(alias => alias.Alias).ToArray()
                }).ToArray();

            return SkillNormalizer.ExtractSkills(text, dictionary).ToArray();
        }
    }
}