namespace BusinessCardAPI.Services.IServices
{
    public interface IEmailServices
    {
        Task<bool> SendEmailAsync(string recipientEmail, string subject, string body);
    }
}
