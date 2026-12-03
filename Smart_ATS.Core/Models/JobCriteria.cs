

namespace Smart_ATS.Core.Models
{

    public class JobCriteria
    {
        public IReadOnlyCollection<string> RequiredSkills { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> PreferredSkills { get; init; } = Array.Empty<string>();

        // 0 means "not applicable" (SRS 6.3)
        public int MinYearsExperience { get; init; }

        /// Minimum education level required
        public EducationLevel MinEducationLevel { get; init; }

        public MatchWeights Weights { get; init; } = MatchWeights.Default;
    }
}
