using BusinessCardAPI.Dto;
using BusinessCardAPI.Services.UnitOfWorks;
using Microsoft.AspNetCore.Identity;
using System.Web;
using BusinessCardAPI.Models;
using BusinessCardAPI.Services.IServices;


namespace BusinessCardAPI.Services;

public class AuthService : IAuthService
{
    private readonly IJwtService _jwtService;
    private readonly UserManager<AppUser> _userManager;
    private readonly IEmailServices _emailService;
    private readonly IConfiguration _configuration;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(UserManager<AppUser> userManager, IJwtService jwtService,
        IEmailServices emailService, IConfiguration configuration, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _emailService = emailService;
        _configuration = configuration;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<RegisterResponseDto>> Register(RegisterUserDto registerUserDto)
    {

        // Check if a user with the same email already exists
        var existingUser = await _userManager.FindByEmailAsync(registerUserDto.Email);
        if (existingUser != null)
        {
            return new Error[]
            {
            new("Registration.Error", "Email is already registered")
            };

        }

        var user = new AppUser
        {
            FullName = registerUserDto.FullName,
            Email = registerUserDto.Email,
            UserName = registerUserDto.Email,

        };

        var confirmEmailUrl = _configuration["ConfirmEmailUrl"];
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedEmail = HttpUtility.UrlEncode(user.Email);
        var encodedToken = HttpUtility.UrlEncode(token);
        var confirmationLink = $"{confirmEmailUrl}?email={encodedEmail}&token={encodedToken}";
        var body =
            @$"Hi {user.FullName}, Please click the link <a href='{confirmationLink}'>here</a> to confirm your account's email";
        var emailResult = await _emailService.SendEmailAsync(user.Email, "Confirm Email", body);

        if (!emailResult)
            return new Error[]
            {
                new("Registration.Error",
                    "Account has been created successfully but error occured while sending verification email")
            };

        var result = await _userManager.CreateAsync(user, registerUserDto.Password);

        if (!result.Succeeded)
            return result.Errors.Select(error => new Error(error.Code, error.Description)).ToArray();

        var Roleresult = await _userManager.AddToRoleAsync(user, "REGULAR");
        if (!Roleresult.Succeeded)
            return result.Errors.Select(error => new Error(error.Code, error.Description)).ToArray();

        return Result.Success(new RegisterResponseDto(token));
    }

    public async Task<Result<LoginResponseDto>> Login(LoginUserDto loginUserDto)
    {
        var user = await _userManager.FindByEmailAsync(loginUserDto.Email);

        if (user is null)
            return new Error[] { new("Auth.Error", "email or password not correct") };

        var isValidUser = await _userManager.CheckPasswordAsync(user, loginUserDto.Password);

        if (!isValidUser)
            return new Error[] { new("Auth.Error", "email or password not correct") };

        // Assuming FullName is a property of the user object
        var fullName = user.FullName;

        var userId = user.Id;

        var email = user.Email;

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtService.GenerateToken(user, roles);

        return new LoginResponseDto(token, fullName, userId, email);
    }


    public async Task<Result> ResetPasswordAsync(ResetPasswordDto resetPasswordDto, string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            return new Error[] { new("Auth.Error", "No user found with the provided email") };

        var resetPasswordResult =
            await _userManager.ResetPasswordAsync(user, token, resetPasswordDto.NewPassword);

        if (!resetPasswordResult.Succeeded)
            return resetPasswordResult.Errors.Select(error => new Error(error.Code, error.Description)).ToArray();

        return Result.Success();
    }

    public async Task<Result<ForgotPasswordResponseDto>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
    {
        var user = await _userManager.FindByEmailAsync(forgotPasswordDto.Email);

        if (user == null)
            return new Error[] { new("Auth.Error", "No user found with the provided email") };

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var resetLink =
            $"{_configuration["ResetPasswordUrl"]}?email={HttpUtility.UrlEncode(user.Email)}&token={HttpUtility.UrlEncode(token)}";

        const string emailSubject = "Your New Password";

        var emailBody =
           @$"Hello {user.FullName}, Please click the link <a href='{resetLink}'>here</a> to reset your password";

        var isSuccessful = await _emailService.SendEmailAsync(forgotPasswordDto.Email, emailSubject, emailBody);
        if (!isSuccessful)
            return new Error[] { new("Auth.Error", "Error occured while sending reset password email") };

        return Result.Success(new ForgotPasswordResponseDto(token));
    }

    public async Task<Result> ConfirmEmail(string email, string token)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return new Error[] { new("Auth.Error", "User not found") };

        var confirmEmailResult = await _userManager.ConfirmEmailAsync(user, token);

        if (!confirmEmailResult.Succeeded)
        {
            return Result.Failure(confirmEmailResult.Errors.Select(e => new Error(e.Code, e.Description)).ToArray());
        }

        user.EmailConfirmed = true;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return Result.Failure(updateResult.Errors.Select(e => new Error(e.Code, e.Description)).ToArray());
        }

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(ChangePasswordDto model, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
            return new Error[] { new("Auth.Error", "email not correct") };

        if (!await _userManager.CheckPasswordAsync(user, model.OldPassword))
            return new Error[] { new("Auth.Error", "password not correct") };

        if (model.NewPassword != model.ConfirmPassword)
            return new Error[] { new("Auth.Error", "Newpassword and Confirmpassword must match") };

        var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
        if (!result.Succeeded)
            return result.Errors.Select(error => new Error(error.Code, error.Description)).ToArray();

        return Result.Success();

    }
}