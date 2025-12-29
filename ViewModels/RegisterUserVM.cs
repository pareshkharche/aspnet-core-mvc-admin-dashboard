using System.ComponentModel.DataAnnotations;

namespace AdminDashboard_UI.ViewModels
{
    public class RegisterUserVM
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(40)]
        public string Username { get; set; }  = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
