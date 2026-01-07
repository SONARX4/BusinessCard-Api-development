namespace BusinessCardAPI.Dto
{
    public record LoginResponseDto(string Token, string FullName, string UserId, string Email);
}
