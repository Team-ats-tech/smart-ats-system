
//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Smart_ATS.BLL.ViewModel.Authentications
{
    public sealed class RegisterPageViewModel
    {
        [Required, StringLength(100)]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare(nameof(Password))]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Register as a recruiter")]
        public bool IsRecruiter { get; set; }

        [StringLength(150)]
        [Display(Name = "Company name")]
        public string? CompanyName { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the privacy and data-processing terms.")]
        public bool ConsentAccepted { get; set; }
    }
}
