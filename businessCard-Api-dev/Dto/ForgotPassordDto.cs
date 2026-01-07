using System.ComponentModel.DataAnnotations;

namespace BusinessCardAPI.Dto
{
    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "Email Address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
    }
}
