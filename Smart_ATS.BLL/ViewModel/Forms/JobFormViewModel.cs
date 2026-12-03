//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Forms
{
    public sealed class JobFormViewModel
    {
        public int? Id { get; set; }

        [Required, StringLength(160)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(10000)]
        public string Description { get; set; } = string.Empty;

        [Required, StringLength(160)]
        public string Location { get; set; } = string.Empty;

        public EmploymentType EmploymentType { get; set; }

        [Range(0, 60)]
        public int MinYearsExperience { get; set; }

        public DAL.Enums.EducationLevel MinEducationLevel { get; set; }

        public bool Publish { get; set; }

        [DataType(DataType.Date)]
        public DateTime ClosingDate { get; set; } = DateTime.UtcNow.Date.AddDays(30);

        [Range(0, 100)]
        public int WeightRequired { get; set; } = 50;

        [Range(0, 100)]
        public int WeightPreferred { get; set; } = 15;

        [Range(0, 100)]
        public int WeightExperience { get; set; } = 25;

        [Range(0, 100)]
        public int WeightEducation { get; set; } = 10;

        public JobStatus Status { get; set; } = JobStatus.Draft;
        public List<int> RequiredSkillIds { get; set; } = new();
        public List<int> PreferredSkillIds { get; set; } = new();
        public IReadOnlyCollection<SkillOptionViewModel> AvailableSkills { get; set; } = Array.Empty<SkillOptionViewModel>();
    }
}
