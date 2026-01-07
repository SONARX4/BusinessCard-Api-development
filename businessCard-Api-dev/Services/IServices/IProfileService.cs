using BusinessCardAPI.Dto;

namespace BusinessCardAPI.Services.IServices
{
    public interface IProfileService
    {
        Task<Result<ProfileDto>> GetProfileAsync(string userId);
        Task<Result> UpdatePasswordAsync(string userId, string newPassword);
        Task<Result<ProfileDto>> UpdateFullNameAsync(string userId, string fullName);
    }
}
