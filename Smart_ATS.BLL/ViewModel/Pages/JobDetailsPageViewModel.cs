//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Pages
{
    public sealed class JobDetailsPageViewModel
    {
        public Job Job { get; init; } = null!;
        public IReadOnlyCollection<string> RequiredSkills { get; init; } = Array.Empty<string>();
        public IReadOnlyCollection<string> PreferredSkills { get; init; } = Array.Empty<string>();
        public int ApplicantCount { get; init; }
    }
}
