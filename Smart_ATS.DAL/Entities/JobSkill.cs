using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    // Join entity: a skill required by a job, with an importance weight (1-5)
    public class JobSkill
    {
        protected int counter = 1;
        protected JobSkill()
        {
            Id = counter++;
        }
        public int Id { get; }

        public int JobId { get; set; }
        public Job Job { get; set; } = null!;

        public int SkillId { get; set; }
        public Skill Skill { get; set; } = null!;

        [Range(1, 5)]
        [Display(Name = "Importance (1-5)")]
        public int Weight { get; set; } = 3;
    }
}
