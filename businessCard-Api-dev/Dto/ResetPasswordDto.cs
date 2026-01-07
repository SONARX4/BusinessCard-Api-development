using System.ComponentModel.DataAnnotations;

namespace BusinessCardAPI.Dto
{
    public class ResetPasswordDto
    {
        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Confirm password is required")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Password and confirm password do not match")]
        public string ConfirmPassword { get; set; }

    }
}
