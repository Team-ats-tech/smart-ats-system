//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Cards
{
    public sealed class CandidateCvCardViewModel
    {
        public int Id { get; init; }
        public string OriginalFileName { get; init; } = string.Empty;
        public double ParsedYears { get; init; }
        public DAL.Enums.EducationLevel EducationLevel { get; init; }
        public bool IsDefault { get; init; }
        public DateTime UploadedAt { get; init; }
        public IReadOnlyCollection<string> Skills { get; init; } = Array.Empty<string>();
    }
}
