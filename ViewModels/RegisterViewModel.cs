using System.ComponentModel.DataAnnotations;

namespace UsersApp.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]

        public string Email { get; set; }
        [Required(ErrorMessage = "password is required.")]
        [DataType(DataType.Password)]
        [StringLength (40,MinimumLength =8,ErrorMessage ="the{0}must be to{2}and at mix{1}character long.")]
        [Compare("confirmPassword",ErrorMessage ="the password and confirm password do not match.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "confirmPassword is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string confirmPassword { get; set; }

    }
}
