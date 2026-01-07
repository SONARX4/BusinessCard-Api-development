using System.ComponentModel.DataAnnotations;

namespace BusinessCardAPI.Dto
{
    public class BusinessCardResponseDto
    {
        public String businessCardId { get; set; }


        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string WorkEmail { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string PersonalEmail { get; set; }

        [Required(ErrorMessage = "Company Name is required")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Position is required")]
        public string Position { get; set; }

        public string CompanyWebsite { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        public string? CardUniqueName { get; set; }
        public DateTimeOffset? CreatedAt { get; set; }
    }
}
