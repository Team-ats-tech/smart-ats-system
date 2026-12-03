//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel
{
    public sealed class MatchPreviewPageViewModel
    {
        public Job Job { get; init; } = null!;
        public MatchResult? Result { get; init; }
        public bool HasCandidateCv { get; init; }
    }
}
