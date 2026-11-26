using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class Job
    {
        protected int counter = 1;
        protected Job()
        {
            Id = counter++;
        }
        public int Id { get; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Company { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        [Required]
        [StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Minimum Years of Experience")]
        [Range(0, 50)]
        public int MinYearsExperience { get; set; } = 0;

        [Display(Name = "Posted On")]
        [DataType(DataType.Date)]
        public DateTime PostedDate { get; set; } = DateTime.UtcNow;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // The recruiter who posted job
        public string? RecruiterId { get; set; }
        public ApplicationUser? Recruiter { get; set; }

        public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
