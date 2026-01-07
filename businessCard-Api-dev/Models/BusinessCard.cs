
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessCardAPI.Models
{
    public class BusinessCard : Entity , IAuditable
    {
            [ForeignKey(nameof(AppUserId))]
            public AppUser AppUser { get; set; }
            public String AppUserId { get; set; }
            public string CompanyName { get; set; }
            public  string FullName { get; set; }
            public string PhoneNumber { get; set; }
            public string? WorkEmail { get; set; }
            public string? PersonalEmail { get; set; }
            public string Address { get; set; }
            public string Position { get; set; }
            public string CompanyWebsite { get; set; }
            public string CardUniqueName { get; set; } 
            public string QrCode { get; set; }
            public int? ScanCount { get; set; } = 0;
            public bool IsActive { get; set; } = false;

            public DateTimeOffset CreatedAt { get; set; }
            public DateTimeOffset UpdatedAt { get; set; }
    }
}
