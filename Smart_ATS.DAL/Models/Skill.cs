using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Models
{
    public class Skill
    {
        protected int counter = 1;
        protected Skill()
        {
            Id = counter++;
        }
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Comma-separated aliases used for matching
        [StringLength(500)]
        public string? Aliases { get; set; }

        public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
    }
}
