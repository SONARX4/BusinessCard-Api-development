using BusinessCardAPI.Dto;
using BusinessCardAPI.Models;
using BusinessCardAPI.Services.IServices;
using BusinessCardAPI.Services.Repositories;
using Microsoft.AspNetCore.Identity;
using BusinessCardAPI.Services.UnitOfWorks;

namespace BusinessCardAPI.Services
{
    public class ProfileService : IProfileService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ProfileService(UserManager<AppUser> userManager, IRepository repository, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ProfileDto>> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Failure<ProfileDto>(new[] { new Error("NotFound", "User not found") });

            var profileDto = new ProfileDto
            {
                Id = user.Id,
                FullName = $"{user.FullName}",
                Email = user.Email,
                Password = string.Empty 
            };

            return Result.Success(profileDto);
        }

        public async Task<Result<ProfileDto>> UpdateFullNameAsync(string userId, string fullName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Result.Failure<ProfileDto>(new[] { new Error("NotFound", "User not found") });
            }

            // Update full name
            if (!string.IsNullOrWhiteSpace(fullName))
            {
                user.FullName = fullName;
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return Result.Failure<ProfileDto>(updateResult.Errors.Select(e => new Error(e.Code, e.Description)));
            }

            var updatedProfileDto = new ProfileDto
            {
                FullName = user.FullName,
            };

            return Result.Success(updatedProfileDto);
        }
        public async Task<Result> UpdatePasswordAsync(string userId, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Result.Failure(new[] { new Error("NotFound", "User not found") });
            }

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, resetToken, newPassword);
                if (!result.Succeeded)
                {
                    return Result.Failure(result.Errors.Select(e => new Error(e.Code, e.Description)));
                }
            }

            return Result.Success();
        }


    }
}

