using Microsoft.Azure.Documents;
using BusinessCardAPI.Models;

namespace BusinessCardAPI.Services
{
    public interface IJwtService
    {
        string GenerateToken(AppUser user, IList<string> roles);

    }
}
