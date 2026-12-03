using Smart_ATS.DAL.Entities;

namespace Smart_ATS.BLL.Validation;

public static class JobWeightsValidator
{
    public static void Validate(Job job)
    {
        ArgumentNullException.ThrowIfNull(job);

        var weights = new[]
        {
            job.WeightRequired,
            job.WeightPreferred,
            job.WeightExperience,
            job.WeightEducation
        };

        if (weights.Any(weight => weight < 0) || weights.Sum(weight => (long)weight) != 100)
            throw new ArgumentException("Job matching weights must be non-negative and total 100.", nameof(job));
    }
}
