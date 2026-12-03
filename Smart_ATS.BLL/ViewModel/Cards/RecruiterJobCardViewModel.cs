//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Cards
{
    public sealed class RecruiterJobCardViewModel
    {
        public int Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Location { get; init; } = string.Empty;
        public JobStatus Status { get; init; }
        public DateTime ClosingDate { get; init; }
        public int Applicants { get; init; }
        public IReadOnlyCollection<RecruiterApplicationCardViewModel> Candidates { get; init; } = Array.Empty<RecruiterApplicationCardViewModel>();
    }
}
