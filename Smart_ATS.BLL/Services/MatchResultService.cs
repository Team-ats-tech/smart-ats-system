using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services
{

    public class MatchResultService : IMatchResultService
    {
        private readonly IJobRepository _jobRepository;
        private readonly ICandidateCvRepository _candidateCvRepository;
        private readonly IMatchingEngine _matchingEngine;

        public MatchResultService(
            IJobRepository jobRepository,
            ICandidateCvRepository candidateCvRepository,
            IMatchingEngine matchingEngine)
        {
            _jobRepository = jobRepository;
            _candidateCvRepository = candidateCvRepository;
            _matchingEngine = matchingEngine;
        }

        public async Task<MatchResult> CalculateAsync(int jobId, int candidateCvId, string candidateId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(jobId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(candidateCvId);
            ArgumentException.ThrowIfNullOrWhiteSpace(candidateId);

            var job = await _jobRepository.GetWithSkillsAsync(jobId)
                ?? throw new KeyNotFoundException($"Job {jobId} was not found.");
            var candidateCv = await _candidateCvRepository.GetWithSkillsAsync(candidateCvId)
                ?? throw new KeyNotFoundException($"CV {candidateCvId} was not found.");
            if (!string.Equals(candidateCv.CandidateId, candidateId, StringComparison.Ordinal))
                throw new UnauthorizedAccessException("The selected CV does not belong to this candidate.");

            var profile = new CvProfile
            {
                Skills = candidateCv.CvSkills
                    .Where(skill => skill.Source == CvSkillSource.Detected)
                    .Select(skill => skill.Skill?.Name ?? throw new InvalidOperationException("CV skills must be loaded before matching."))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray(),
                YearsOfExperience = candidateCv.ParsedYears,
                EducationLevel = (Smart_ATS.Core.Models.EducationLevel)(int)candidateCv.ParsedEducationLevel
            };

            return _matchingEngine.Calculate(job, profile);
        }
    }
}