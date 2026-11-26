using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    
    public class Application
    {
        protected static int counter = 1;        
        protected Application()
        {
            Id = counter++;
        }
        
        public int Id { get; }

        public int JobId { get; set; }
        public Job Job { get; set; } = null!;

        public int CandidateProfileId { get; set; }
        public CandidateProfile CandidateProfile { get; set; } = null!;

        // Path to the uploaded CV file (relative to wwwroot)
        [StringLength(500)]
        public string? CvFilePath { get; set; }

        // Raw text extracted from the CV
        public string? CvText { get; set; }

        // Skills detected in the CV (comma-separated skill names)
        public string? ExtractedSkills { get; set; }

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

        [Display(Name = "Applied On")]
        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;

        public MatchResult? MatchResult { get; set; }
        public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = new List<ApplicationStatusHistory>();
    }
}
