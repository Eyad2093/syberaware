namespace IBT.Infrastructure.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string toName, string subject, string body);
        Task SendMagicLinkAsync(string toEmail, string toName, string magicLinkUrl);
    }
}