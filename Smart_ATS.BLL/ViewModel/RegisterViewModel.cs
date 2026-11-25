
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Smart_ATS.BLL.ViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Enter Fname")]
        [Display(Name = "First Name")]
        public required string Fname { get; set; }
        [Display(Name = "Last Name")]
        public required string Lname { get; set; }
        [Required(ErrorMessage = "Username Requried")]
        public required string Username { get; set; }

        [Required(ErrorMessage = "Email Requried")]
        [EmailAddress]
        public required string Email { get; set; }
        [DataType(DataType.Password)]
        [Required]
        public required string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        [Display(Name = "Confirm Password")]
        public required string ConfirmPassword { get; set; }
        public required string Address { get; set; }
        public string? Phone { get; set; }
    }
}
