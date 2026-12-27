using MVCDemo03.MailHelper;

namespace MVCDemo03.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email, CancellationToken ct);
    }
}
