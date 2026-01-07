using Microsoft.AspNetCore.Identity;

namespace BusinessCardAPI.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public ICollection<BusinessCard> BusinessCards { get; set; } = new List<BusinessCard>();
    }
}
