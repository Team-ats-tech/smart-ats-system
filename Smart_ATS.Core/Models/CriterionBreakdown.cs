namespace Smart_ATS.Core.Models
{

    public class CriterionBreakdown
    {
        // "Required, "Preferred, Experience, Education" Skills
        public string CriterionName { get; init; } = string.Empty;

        // 0..1 — not good when IsApplicable is false.
        public bool IsApplicable { get; init; }

        public double PartialScore { get; init; }

        //The origin weight from  job, before any reallocation (SRS #6.4).
        public int Weight { get; init; }

        //The weight after reallocation between applicable criteria only (SRS #6.5).
        public double EffectiveWeight { get; init; }

        // contributes to the final 0–100 score
        public double PointContribution { get; init; }
    }
}