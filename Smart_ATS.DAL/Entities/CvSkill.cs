using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class CvSkill
    {
        public int CvId { get; set; }
        public CandidateCv Cv { get; set; } = null!;

        public int SkillId { get; set; }
        public Skill Skill { get; set; } = null!;

        public CvSkillSource Source { get; set; }
    }
}
