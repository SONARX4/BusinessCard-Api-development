using System.ComponentModel.DataAnnotations;

namespace BusinessCardAPI.Dto
{
    public class UpdateFullNameDto
    {
        [Required]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters.")]
        public string FullName { get; set; }
    }

}
