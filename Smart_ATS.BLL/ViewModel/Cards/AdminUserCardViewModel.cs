//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Cards
{
    public sealed class AdminUserCardViewModel
    {
        public string Id { get; init; } = string.Empty;
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string? CompanyName { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
