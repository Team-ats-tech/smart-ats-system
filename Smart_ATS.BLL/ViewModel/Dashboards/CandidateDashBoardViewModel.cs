//using Smart_ATS.ِCore.Models;
using Smart_ATS.BLL.ViewModel.Cards;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Dashboards
{
    public sealed class CandidateDashboardViewModel
    {
        public string FullName { get; init; } = string.Empty;
        public IReadOnlyCollection<CandidateCvCardViewModel> Cvs { get; init; } = Array.Empty<CandidateCvCardViewModel>();
        public IReadOnlyCollection<ApplicationCardViewModel> Applications { get; init; } = Array.Empty<ApplicationCardViewModel>();
    }
}
