

namespace Smart_ATS.Core.Models
{
    public class CvProfile
    {
        // Normalized, de-duplicated skill names (after alias resolution) found in the CV text
        public IReadOnlyCollection<string> Skills { get; init; } = Array.Empty<string>();

        public double YearsOfExperience { get; init; }
        public EducationLevel EducationLevel { get; init; }

    }
}
