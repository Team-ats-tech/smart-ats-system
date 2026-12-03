using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    
    public class Application
    {
        public int Id { get; set; }

        public int JobId { get; set; }
        public Job Job { get; set; } = null!;

        public string CandidateId { get; set; } = string.Empty;
        public ApplicationUser Candidate { get; set; } = null!;

        // file name of the frozen CV copy
        public string CvSnapshotFile { get; set; } = string.Empty;

        // extracted data (skills/experience/education), taken at submission time
        public string CvSnapshotData { get; set; } = string.Empty;

        public ApplicationStage Status { get; set; } = ApplicationStage.Submitted;

        // 0–100 snapshot score,at submission and changed only by a confirmed recompute (BR-06)
        public int MatchScore { get; set; }

        // (MatchResult from SmartATS.Core) (FR-MATCH-06)
        public string MatchReport { get; set; } = string.Empty;

        public int WeightsVersionUsed { get; set; }

        // True -> candidate manually corrected the parsed experience (FR-PARSE-09)
        public bool YearsEdited { get; set; }

        // True -> candidate manually corrected the parsed education (FR-PARSE-09)
        public bool EducationEdited { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = new List<ApplicationStatusHistory>();
        public ICollection<RecruiterNote> Notes { get; set; } = new List<RecruiterNote>();
        public Interview? Interview { get; set; }
    }
}
