using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class MatchResult
    {

        protected int counter = 1;
        protected MatchResult()
        {
            Id = counter++;
        }
        public int Id { get; }

        public int ApplicationId { get; set; }
        public Application Application { get; set; } = null!;

        [Display(Name = "Match Score")]
        [Range(0, 100)]
        public double Score { get; set; }

        // Comma-separated skill names that matched the job requirements
        public string? MatchedSkills { get; set; }

        // Comma-separated required skills not found in the CV
        public string? MissingSkills { get; set; }

        // Human-readable explanation of how the score was computed
        public string? Explanation { get; set; }

        // Suggestions to help the candidate present their real skills better
        public string? Suggestions { get; set; }

        public DateTime ComputedDate { get; set; } = DateTime.UtcNow;
    }
}
