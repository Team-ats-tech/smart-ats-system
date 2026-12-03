using System.ComponentModel.DataAnnotations;
namespace Smart_ATS.DAL.Entities
{
    public class Skill
    {
        public int Id { get; set; }

        // name shown everywhere (e.g. "JavaScript") 
        public string Name { get; set; } = string.Empty;

        // "Programming languages", "Frameworks", "Databases", "Tools" (FR-ADMIN-03) 
        public string Category { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<SkillAlias> Aliases { get; set; } = new List<SkillAlias>();
        public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
        public ICollection<CvSkill> CvSkills { get; set; } = new List<CvSkill>();
    }
}
