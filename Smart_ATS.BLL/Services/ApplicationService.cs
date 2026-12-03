using System.Text.Json;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services
{

    public class ApplicationService : IApplicationService
    {
        private readonly IApplicationRepository _applicationRepository;
        private readonly IJobRepository _jobRepository;
        private readonly ICandidateCvRepository _candidateCvRepository;
        private readonly IMatchResultService _matchResultService;

        public ApplicationService(
            IApplicationRepository applicationRepository,
            IJobRepository jobRepository,
            ICandidateCvRepository candidateCvRepository,
            IMatchResultService matchResultService)
        {
            _applicationRepository = applicationRepository;
            _jobRepository = jobRepository;
            _candidateCvRepository = candidateCvRepository;
            _matchResultService = matchResultService;
        }

        public Task<Application?> GetDetailsAsync(int applicationId) =>
            _applicationRepository.GetDetailsAsync(applicationId);

        public Task<IEnumerable<Application>> GetForJobAsync(int jobId) =>
            _applicationRepository.GetForJobAsync(jobId);

        public Task<IEnumerable<Application>> GetForCandidateAsync(string candidateId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(candidateId);
            return _applicationRepository.GetForCandidateAsync(candidateId);
        }

        public async Task<Application> SubmitAsync(int jobId, string candidateId, int candidateCvId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(candidateId);

            var job = await _jobRepository.GetWithSkillsAsync(jobId)
                ?? throw new KeyNotFoundException($"Job {jobId} was not found.");
            if (job.Status != JobStatus.Open)
                throw new InvalidOperationException("Applications can only be submitted to open jobs.");

            var candidateCv = await _candidateCvRepository.GetWithSkillsAsync(candidateCvId)
                ?? throw new KeyNotFoundException($"CV {candidateCvId} was not found.");
            if (!string.Equals(candidateCv.CandidateId, candidateId, StringComparison.Ordinal))
                throw new UnauthorizedAccessException("The selected CV does not belong to this candidate.");

            if (await _applicationRepository.ExistsAsync(jobId, candidateId))
                throw new InvalidOperationException("This candidate has already applied to the job.");

            var matchResult = await _matchResultService.CalculateAsync(jobId, candidateCvId, candidateId);
            var snapshot = new CvProfile
            {
                Skills = candidateCv.CvSkills
                    .Where(skill => skill.Source == CvSkillSource.Detected)
                    .Select(skill => skill.Skill.Name)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray(),
                YearsOfExperience = candidateCv.ParsedYears,
                EducationLevel = (Smart_ATS.Core.Models.EducationLevel)(int)candidateCv.ParsedEducationLevel
            };

            var application = new Application
            {
                JobId = jobId,
                CandidateId = candidateId,
                CvSnapshotFile = candidateCv.StoredFileName,
                CvSnapshotData = JsonSerializer.Serialize(snapshot),
                Status = ApplicationStage.Submitted,
                MatchScore = matchResult.Score ?? 0,
                MatchReport = JsonSerializer.Serialize(matchResult),
                WeightsVersionUsed = job.WeightsVersion,
                SubmittedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _applicationRepository.Addasync(application);
            await _applicationRepository.AddStatusHistoryAsync(new ApplicationStatusHistory
            {
                ApplicationId = application.Id,
                FromStatus = ApplicationStage.Submitted,
                ToStatus = ApplicationStage.Submitted,
                ChangedById = candidateId,
                Note = "Application submitted."
            });

            return application;
        }

        public async Task ChangeStageAsync(
            int applicationId,
            ApplicationStage newStage,
            string? changedById,
            string? rejectionReason = null)
        {
            if (!Enum.IsDefined(newStage))
                throw new ArgumentOutOfRangeException(nameof(newStage));

            var application = await _applicationRepository.GetDetailsAsync(applicationId)
                ?? throw new KeyNotFoundException($"Application {applicationId} was not found.");
            var previousStage = application.Status;

            if (!CanTransition(previousStage, newStage))
                throw new InvalidOperationException($"The application cannot move from {previousStage} to {newStage}.");
            if (newStage == ApplicationStage.Rejected && string.IsNullOrWhiteSpace(rejectionReason))
                throw new ArgumentException("A rejection reason is required.", nameof(rejectionReason));

            application.Status = newStage;
            application.UpdatedAt = DateTime.UtcNow;
            await _applicationRepository.Updateasync(application);
            await _applicationRepository.AddStatusHistoryAsync(new ApplicationStatusHistory
            {
                ApplicationId = application.Id,
                FromStatus = previousStage,
                ToStatus = newStage,
                ChangedById = changedById,
                RejectionReason = newStage == ApplicationStage.Rejected ? rejectionReason!.Trim() : null
            });
        }

        public async Task AddNoteAsync(int applicationId, string authorId, string text)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(authorId);
            ArgumentException.ThrowIfNullOrWhiteSpace(text);

            if (await _applicationRepository.GetDetailsAsync(applicationId) is null)
                throw new KeyNotFoundException($"Application {applicationId} was not found.");

            await _applicationRepository.AddNoteAsync(new RecruiterNote
            {
                ApplicationId = applicationId,
                AuthorId = authorId,
                Text = text.Trim()
            });
        }

        public async Task SetInterviewAsync(
            int applicationId,
            DateTime scheduledAt,
            InterviewMode mode,
            string locationOrLink)
        {
            if (scheduledAt <= DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(scheduledAt), "The interview must be scheduled in the future.");
            if (!Enum.IsDefined(mode))
                throw new ArgumentOutOfRangeException(nameof(mode));
            ArgumentException.ThrowIfNullOrWhiteSpace(locationOrLink);

            if (await _applicationRepository.GetDetailsAsync(applicationId) is null)
                throw new KeyNotFoundException($"Application {applicationId} was not found.");

            await _applicationRepository.SetInterviewAsync(new Interview
            {
                ApplicationId = applicationId,
                ScheduledAt = scheduledAt,
                Mode = mode,
                LocationOrLink = locationOrLink.Trim()
            });
        }

        private static bool CanTransition(ApplicationStage from, ApplicationStage to)
        {
            if (from == to || from is ApplicationStage.Accepted or ApplicationStage.Rejected or ApplicationStage.Withdrawn)
                return false;

            if (to is ApplicationStage.Rejected or ApplicationStage.Withdrawn)
                return true;

            return (from, to) switch
            {
                (ApplicationStage.Submitted, ApplicationStage.UnderReview) => true,
                (ApplicationStage.UnderReview, ApplicationStage.Shortlisted) => true,
                (ApplicationStage.Shortlisted, ApplicationStage.InterviewInvited) => true,
                (ApplicationStage.InterviewInvited, ApplicationStage.Interviewed) => true,
                (ApplicationStage.Interviewed, ApplicationStage.Accepted) => true,
                _ => false
            };
        }
    }
}