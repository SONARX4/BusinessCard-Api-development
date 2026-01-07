using BusinessCardAPI.Dto;

namespace BusinessCardAPI.Services.IServices;

public interface IAuthService
{
    Task<Result<RegisterResponseDto>> Register(RegisterUserDto registerUserDto);
    Task<Result<LoginResponseDto>> Login(LoginUserDto loginUserDto);
    Task<Result> ResetPasswordAsync(ResetPasswordDto resetPasswordDto, string email, string token);
    Task<Result<ForgotPasswordResponseDto>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
    Task<Result> ConfirmEmail(string email, string token);
    Task<Result> ChangePasswordAsync(ChangePasswordDto changePasswordDto, string email);
}