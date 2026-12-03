using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services
{

    public sealed class CandidateCvService : ICandidateCvService
    {
        private const int MaximumFileSizeBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".docx" };

        private readonly ICandidateCvRepository _candidateCvRepository;
        private readonly ISkillRepository _skillRepository;
        private readonly ICvParsingService _cvParsingService;
        private readonly string _storageDirectory;

        public CandidateCvService(
            ICandidateCvRepository candidateCvRepository,
            ISkillRepository skillRepository,
            ICvParsingService cvParsingService,
            string storageDirectory)
        {
            _candidateCvRepository = candidateCvRepository;
            _skillRepository = skillRepository;
            _cvParsingService = cvParsingService;
            _storageDirectory = storageDirectory;
        }

        public async Task<IReadOnlyCollection<CandidateCv>> GetForCandidateAsync(string candidateId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(candidateId);
            var cvs = await _candidateCvRepository.GetForCandidateAsync(candidateId);
            return cvs.ToArray();
        }

        public async Task<CandidateCv> UploadAsync(Stream fileStream, string fileName, string contentType, string candidateId, bool makeDefault)
        {
            ArgumentNullException.ThrowIfNull(fileStream);
            ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
            ArgumentException.ThrowIfNullOrWhiteSpace(candidateId);
            if (!fileStream.CanRead)
                throw new ArgumentException("The uploaded CV stream must be readable.", nameof(fileStream));

            var extension = Path.GetExtension(fileName);
            if (!AllowedExtensions.Contains(extension))
                throw new ArgumentException("Only PDF and DOCX files are accepted.", nameof(fileName));

            await using var memory = new MemoryStream();
            var buffer = new byte[81920];
            int bytesRead;
            while ((bytesRead = await fileStream.ReadAsync(buffer.AsMemory())) > 0)
            {
                if (memory.Length + bytesRead > MaximumFileSizeBytes)
                    throw new ArgumentException("The CV must not exceed 5 MB.", nameof(fileStream));
                await memory.WriteAsync(buffer.AsMemory(0, bytesRead));
            }
            if (memory.Length == 0)
                throw new ArgumentException("The CV file is empty.", nameof(fileStream));

            memory.Position = 0;
            var parsed = await _cvParsingService.ParseAsync(memory, Path.GetFileName(fileName));
            var cvSkills = new List<CvSkill>();
            foreach (var detectedSkill in parsed.DetectedSkills)
            {
                var skill = await _skillRepository.FindByNameOrAliasAsync(detectedSkill);
                if (skill is not null && cvSkills.All(existing => existing.SkillId != skill.Id))
                    cvSkills.Add(new CvSkill { SkillId = skill.Id, Source = CvSkillSource.Detected });
            }

            Directory.CreateDirectory(_storageDirectory);
            var storedFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var fullPath = Path.Combine(_storageDirectory, storedFileName);
            memory.Position = 0;
            await using (var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                await memory.CopyToAsync(output);

            var cv = new CandidateCv
            {
                CandidateId = candidateId,
                OriginalFileName = Path.GetFileName(fileName),
                StoredFileName = storedFileName,
                ContentType = contentType,
                SizeBytes = memory.Length,
                ParsedYears = parsed.DetectedYearsOfExperience,
                ParsedEducationLevel = (EducationLevel)(int)parsed.DetectedEducationLevel,
                IsDefault = false,
                CvSkills = cvSkills
            };

            await _candidateCvRepository.Addasync(cv);
            if (makeDefault || await _candidateCvRepository.GetDefaultAsync(candidateId) is null)
            {
                await _candidateCvRepository.ClearDefaultAsync(candidateId);
                cv.IsDefault = true;
                await _candidateCvRepository.Updateasync(cv);
            }

            return cv;
        }

        public async Task SetDefaultAsync(int cvId, string candidateId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cvId);
            ArgumentException.ThrowIfNullOrWhiteSpace(candidateId);

            var cv = await _candidateCvRepository.GetWithSkillsAsync(cvId)
                ?? throw new KeyNotFoundException($"CV {cvId} was not found.");
            if (!string.Equals(cv.CandidateId, candidateId, StringComparison.Ordinal))
                throw new UnauthorizedAccessException("The CV does not belong to this candidate.");

            await _candidateCvRepository.ClearDefaultAsync(candidateId);
            cv.IsDefault = true;
            await _candidateCvRepository.Updateasync(cv);
        }
    }
}