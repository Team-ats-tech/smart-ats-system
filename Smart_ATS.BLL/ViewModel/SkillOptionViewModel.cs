//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel
{
    public sealed class SkillOptionViewModel
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Category { get; init; } = string.Empty;
    }
}
