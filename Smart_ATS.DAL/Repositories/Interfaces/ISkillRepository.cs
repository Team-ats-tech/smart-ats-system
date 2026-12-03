using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Repositories.Interfaces;

public interface ISkillRepository : IGenericRepository<Skill>
{
    Task<IEnumerable<Skill>> GetActiveAsync();

    // Case-insensitive lookup by canonical name OR any of its aliases (FR-PARSE-03/04)
    Task<Skill?> FindByNameOrAliasAsync(string text);

    Task<bool> AliasExistsAsync(string alias);
    Task AddAliasAsync(SkillAlias alias);
}
