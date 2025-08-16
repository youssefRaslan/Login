using System.ComponentModel.DataAnnotations;

namespace UsersApp.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "password is required.")]
        [DataType(DataType.Password)]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "the{0}must be to{2}and at mix{1}character long.")]
        [Compare("NewconfirmNewPassword", ErrorMessage = "the password and confirm password do not match.")]
        [Display(Name = " New Password")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "confirmPassword is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]
        public string NewconfirmNewPassword { get; set; }
    }
}
