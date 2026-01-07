using BusinessCardAPI.Dto;
using BusinessCardAPI.Extension;
using BusinessCardAPI.Models;
using BusinessCardAPI.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Security;

namespace BusinessCardAPI.Controller;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly UserManager <AppUser> _userManager;

    public AuthController(IAuthService authService, UserManager<AppUser> userManager  )
    {
        _authService = authService;
        _userManager = userManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto registerUserDto)
    {
        var result = await _authService.Register(registerUserDto);

        if (result.IsFailure)
            return BadRequest(ResponseDto<object>.Failure(result.Errors));

        return Ok(ResponseDto<object>.Success(result.Data,"Registerred successfully"));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        var user = await _userManager.GetUserAsync(User);
        if (!ModelState.IsValid)
        {
            return BadRequest(ResponseDto<object>.Failure(ModelState.GetErrors()));
        }
        var changePasswordResult = await _authService.ChangePasswordAsync(changePasswordDto, user.Email);
        if (changePasswordResult.IsFailure)
            return BadRequest(ResponseDto<object>.Failure(changePasswordResult.Errors));

        return Ok(ResponseDto<object>.Success(changePasswordResult, "Password Changed Successfully"));
    }
   
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserDto loginUserDto)
    {
        var result = await _authService.Login(loginUserDto);

        if (result.IsFailure)
            return BadRequest(ResponseDto<object>.Failure(result.Errors));

        return Ok(ResponseDto<object>.Success(result.Data));
    }

    //[Authorize]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword( [FromQuery] string email,[FromQuery] string token, [FromBody] ResetPasswordDto resetPasswordDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ResponseDto<object>.Failure(ModelState.GetErrors()));
        }
        var resetPasswordResult = await _authService.ResetPasswordAsync(resetPasswordDto, email, token);

        if (resetPasswordResult.IsFailure)
            return BadRequest(ResponseDto<object>.Failure(resetPasswordResult.Errors));

        return Ok(ResponseDto<object>.Success(resetPasswordResult, "Password reset successful"));
    }


    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordDto forgotPasswordDto)
    {
        var result = await _authService.ForgotPasswordAsync(forgotPasswordDto);

        if (result.IsFailure)
            return BadRequest(ResponseDto<object>.Failure(result.Errors));

        return Ok(ResponseDto<object>.Success(result.Data, "Reset Password Token Generated Successfully"));
    }

    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] string email, [FromQuery] string token)
    {
        var result = await _authService.ConfirmEmail(email, token);

        if (result.IsFailure)
            return BadRequest(ResponseDto<object>.Failure(result.Errors));
        return Ok(ResponseDto<object>.Success(result, "Email Confirmed Successfully"));
    }

   
}