using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class CandidateProfile
    {


        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        [StringLength(100)]
        public string? Headline { get; set; }

        [Display(Name = "Years of Experience")]
        [Range(0, 50)]
        public int YearsOfExperience { get; set; } = 0;

        [StringLength(2000)]
        public string? Summary { get; set; }

        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
