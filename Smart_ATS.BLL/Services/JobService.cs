using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.Validation;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services
{

    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;

        public JobService(IJobRepository jobRepository) => _jobRepository = jobRepository;

        public Task<IEnumerable<Job>> GetOpenJobsAsync() => _jobRepository.GetOpenJobsAsync();

        public Task<IEnumerable<Job>> GetByRecruiterAsync(string recruiterId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(recruiterId);
            return _jobRepository.GetByRecruiterAsync(recruiterId);
        }

        public Task<Job?> GetWithSkillsAsync(int jobId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(jobId);
            return _jobRepository.GetWithSkillsAsync(jobId);
        }

        public async Task<Job> CreateAsync(Job job, string recruiterId)
        {
            ArgumentNullException.ThrowIfNull(job);
            ArgumentException.ThrowIfNullOrWhiteSpace(recruiterId);
            JobWeightsValidator.Validate(job);
            ValidateJobFields(job);

            var created = CopyFields(job, new Job());
            created.JobSkills = CopySkills(job.JobSkills);
            created.RecruiterId = recruiterId;
            created.CreatedAt = DateTime.UtcNow;
            created.UpdatedAt = created.CreatedAt;
            created.WeightsVersion = 1;

            await _jobRepository.Addasync(created);
            return created;
        }

        public async Task<Job> UpdateAsync(Job job, string recruiterId)
        {
            ArgumentNullException.ThrowIfNull(job);
            ArgumentException.ThrowIfNullOrWhiteSpace(recruiterId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(job.Id);
            JobWeightsValidator.Validate(job);
            ValidateJobFields(job);

            var existing = await _jobRepository.GetWithSkillsAsync(job.Id)
                ?? throw new KeyNotFoundException($"Job {job.Id} was not found.");
            if (!string.Equals(existing.RecruiterId, recruiterId, StringComparison.Ordinal))
                throw new UnauthorizedAccessException("The recruiter does not own this job.");

            var matchingConfigurationChanged = HasMatchingConfigurationChanged(existing, job);
            CopyFields(job, existing);
            existing.JobSkills.Clear();
            foreach (var skill in CopySkills(job.JobSkills))
                existing.JobSkills.Add(skill);
            if (matchingConfigurationChanged)
                existing.WeightsVersion++;
            existing.UpdatedAt = DateTime.UtcNow;

            await _jobRepository.Updateasync(existing);
            return existing;
        }

        public async Task CloseAsync(int jobId, string recruiterId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(jobId);
            ArgumentException.ThrowIfNullOrWhiteSpace(recruiterId);

            var job = await _jobRepository.GetWithSkillsAsync(jobId)
                ?? throw new KeyNotFoundException($"Job {jobId} was not found.");
            if (!string.Equals(job.RecruiterId, recruiterId, StringComparison.Ordinal))
                throw new UnauthorizedAccessException("The recruiter does not own this job.");

            job.Status = Smart_ATS.DAL.Enums.JobStatus.Closed;
            job.UpdatedAt = DateTime.UtcNow;
            await _jobRepository.Updateasync(job);
        }

        private static Job CopyFields(Job source, Job destination)
        {
            destination.Title = source.Title.Trim();
            destination.Description = source.Description.Trim();
            destination.Location = source.Location.Trim();
            destination.EmploymentType = source.EmploymentType;
            destination.MinYearsExperience = source.MinYearsExperience;
            destination.MinEducationLevel = source.MinEducationLevel;
            destination.Status = source.Status;
            destination.ClosingDate = source.ClosingDate;
            destination.WeightRequired = source.WeightRequired;
            destination.WeightPreferred = source.WeightPreferred;
            destination.WeightExperience = source.WeightExperience;
            destination.WeightEducation = source.WeightEducation;
            return destination;
        }

        private static ICollection<JobSkill> CopySkills(IEnumerable<JobSkill> skills)
        {
            var entries = skills.ToList();
            if (entries.Any(skill => skill.SkillId <= 0) || entries.Select(skill => skill.SkillId).Distinct().Count() != entries.Count)
                throw new ArgumentException("Job skills must have unique, valid skill IDs.", nameof(skills));
            if (entries.Any(skill => !Enum.IsDefined(skill.Type)))
                throw new ArgumentException("A job skill has an invalid type.", nameof(skills));

            return entries.Select(skill => new JobSkill
            {
                SkillId = skill.SkillId,
                Type = skill.Type
            }).ToList();
        }

        private static void ValidateJobFields(Job job)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(job.Title);
            ArgumentException.ThrowIfNullOrWhiteSpace(job.Description);
            ArgumentException.ThrowIfNullOrWhiteSpace(job.Location);
            ArgumentOutOfRangeException.ThrowIfNegative(job.MinYearsExperience);
            if (!Enum.IsDefined(job.EmploymentType) || !Enum.IsDefined(job.MinEducationLevel) || !Enum.IsDefined(job.Status))
                throw new ArgumentException("The job contains an invalid enum value.", nameof(job));
        }

        private static bool HasMatchingConfigurationChanged(Job current, Job updated)
        {
            return current.MinYearsExperience != updated.MinYearsExperience
                || current.MinEducationLevel != updated.MinEducationLevel
                || current.WeightRequired != updated.WeightRequired
                || current.WeightPreferred != updated.WeightPreferred
                || current.WeightExperience != updated.WeightExperience
                || current.WeightEducation != updated.WeightEducation
                || !current.JobSkills
                    .Select(skill => (skill.SkillId, skill.Type))
                    .OrderBy(skill => skill.SkillId)
                    .ThenBy(skill => skill.Type)
                    .SequenceEqual(updated.JobSkills
                        .Select(skill => (skill.SkillId, skill.Type))
                        .OrderBy(skill => skill.SkillId)
                        .ThenBy(skill => skill.Type));
        }
    }
}