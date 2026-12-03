//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Pages
{
    public sealed class ApplicationDetailsPageViewModel
    {
        public Application Application { get; init; } = null!;
        public MatchResult? MatchResult { get; init; }
        public string? RejectionReason { get; init; }
    }
}
