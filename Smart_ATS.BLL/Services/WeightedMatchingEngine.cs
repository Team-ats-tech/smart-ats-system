using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.Validation;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;

namespace Smart_ATS.BLL.Services
{

    public class WeightedMatchingEngine : IMatchingEngine
    {
        private readonly Smart_ATS.Core.Matcing.IMatchingEngine _coreEngine;

        public WeightedMatchingEngine(Smart_ATS.Core.Matcing.IMatchingEngine coreEngine) => _coreEngine = coreEngine;

        public MatchResult Calculate(Job job, CvProfile candidate)
        {
            ArgumentNullException.ThrowIfNull(job);
            ArgumentNullException.ThrowIfNull(candidate);
            JobWeightsValidator.Validate(job);

            var criteria = new JobCriteria
            {
                RequiredSkills = job.JobSkills
                    .Where(skill => skill.Type == SkillType.Required)
                    .Select(skill => skill.Skill?.Name ?? throw new InvalidOperationException("Job skills must be loaded before matching."))
                    .ToArray(),
                PreferredSkills = job.JobSkills
                    .Where(skill => skill.Type == SkillType.Preferred)
                    .Select(skill => skill.Skill?.Name ?? throw new InvalidOperationException("Job skills must be loaded before matching."))
                    .ToArray(),
                MinYearsExperience = job.MinYearsExperience,
                MinEducationLevel = MapEducationLevel(job.MinEducationLevel),
                Weights = new MatchWeights
                {
                    Required = job.WeightRequired,
                    Preferred = job.WeightPreferred,
                    Experience = job.WeightExperience,
                    Education = job.WeightEducation
                }
            };

            var cvProfile = new CvProfile
            {
                Skills = candidate.Skills,
                YearsOfExperience = candidate.YearsOfExperience,
                EducationLevel = MapEducationLevel((Smart_ATS.DAL.Enums.EducationLevel)(int)candidate.EducationLevel)
            };

            if (!double.IsFinite(cvProfile.YearsOfExperience) || cvProfile.YearsOfExperience < 0)
                throw new ArgumentOutOfRangeException(nameof(candidate), "Candidate experience must be a finite, non-negative number.");

            return _coreEngine.Calculate(criteria, cvProfile);
        }

        private static Smart_ATS.Core.Models.EducationLevel MapEducationLevel(Smart_ATS.DAL.Enums.EducationLevel level)
        {
            if (!Enum.IsDefined(level))
                throw new ArgumentOutOfRangeException(nameof(level));
            return (Smart_ATS.Core.Models.EducationLevel)(int)level;
        }
    }
}