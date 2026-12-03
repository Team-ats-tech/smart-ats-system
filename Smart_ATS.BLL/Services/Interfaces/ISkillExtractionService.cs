using Smart_ATS.DAL.Entities;

namespace Smart_ATS.BLL.Services.Interfaces
{

    public interface ISkillExtractionService
    {
        IReadOnlyCollection<string> ExtractSkills(string text, IEnumerable<Skill> knownSkills);
    }
}