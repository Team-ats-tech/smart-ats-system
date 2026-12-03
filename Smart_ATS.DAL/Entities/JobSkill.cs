using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;
namespace Smart_ATS.DAL.Entities
{
    // Join entity: an importance weight (1-5) for each skill in the job
    public class JobSkill
    {
        public int JobId { get; set; }
        public Job Job { get; set; } = null!;

        public int SkillId { get; set; }
        public Skill Skill { get; set; } = null!;

        public SkillType Type { get; set; }
    }
}
