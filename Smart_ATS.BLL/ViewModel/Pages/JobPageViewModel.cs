//using Smart_ATS.ِCore.Models;
using Smart_ATS.BLL.ViewModel.Cards;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Pages
{
    public class JobsPageViewModel
    {
        public IReadOnlyCollection<JobCardViewModel> Jobs { get; init; } = Array.Empty<JobCardViewModel>();
        public string? Search { get; init; }
    }
}
