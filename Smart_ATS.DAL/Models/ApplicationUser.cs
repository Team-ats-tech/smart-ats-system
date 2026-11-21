using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        public CandidateProfile? CandidateProfile { get; set; }
    }
}
