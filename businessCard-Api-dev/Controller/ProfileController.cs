using BusinessCardAPI.Dto;
using BusinessCardAPI.Models;
using BusinessCardAPI.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BusinessCardAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;
        private readonly UserManager<AppUser> _userManager;

        public ProfileController(IProfileService profileService, UserManager<AppUser> userManager)
        {
            _profileService = profileService;
            _userManager = userManager;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(ResponseDto<ProfileDto>.Failure(new[] { new Error("Unauthorized", "User is not authenticated.") }));
            }

            var result = await _profileService.GetProfileAsync(user.Id);
            if (result.IsSuccess)
            {
                return Ok(ResponseDto<ProfileDto>.Success(result.Data, "Profile retrieved successfully."));
            }

            return NotFound(ResponseDto<ProfileDto>.Failure(result.Errors));
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateFullName([FromBody] UpdateFullNameDto updateFullNameDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ResponseDto<object>.Failure(ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => new Error("ValidationError", e.ErrorMessage))));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(ResponseDto<object>.Failure(new[] { new Error("Unauthorized", "User is not authenticated.") }));
            }

            var result = await _profileService.UpdateFullNameAsync(user.Id, updateFullNameDto.FullName);

            if (result.IsSuccess)
            {
                return Ok(ResponseDto<object>.Success("Full name updated successfully"));
            }

            return BadRequest(ResponseDto<object>.Failure(result.Errors));
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordDto updatePasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ResponseDto<object>.Failure(ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => new Error("ValidationError", e.ErrorMessage))));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(ResponseDto<object>.Failure(new[] { new Error("Unauthorized", "User is not authenticated.") }));
            }

            var result = await _profileService.UpdatePasswordAsync(user.Id, updatePasswordDto.Password);

            if (result.IsSuccess)
            {
                return Ok(ResponseDto<object>.Success("Password updated successfully"));
            }

            return BadRequest(ResponseDto<object>.Failure(result.Errors));
        }


    }
}
