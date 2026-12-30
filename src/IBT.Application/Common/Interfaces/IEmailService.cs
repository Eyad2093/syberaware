namespace IBT.Application.Common.Interfaces
{

    public interface IEmailService
    {
        Task SendMagicLinkAsync(string email, string magicLink, CancellationToken cancellationToken = default);
        Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
        Task SendEmailAsync(IEnumerable<string> recipients, string subject, string body, CancellationToken cancellationToken = default);
    }
}
