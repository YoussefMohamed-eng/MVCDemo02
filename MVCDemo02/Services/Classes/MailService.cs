using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MVCDemo03.MailHelper;
using MVCDemo03.Services.Interfaces;
using IMailService = MVCDemo03.Services.Interfaces.IMailService;

namespace MVCDemo03.Services.Classes
{
    public class MailService : IMailService
    {

        private readonly MailSettings _settings;
        public MailService(IOptions<MailSettings> options) => _settings = options.Value;
       

        public async Task SendEmailAsync(Email email, CancellationToken ct)
        {
            var mail = new MimeMessage
            {
                Subject = email.Subject
            };
            mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html")
            {
                Text = email.Body
            };
            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls, ct);
            await smtp.AuthenticateAsync(_settings.Email, _settings.Password, ct);
            await smtp.SendAsync(mail, ct);
            await smtp.DisconnectAsync(true, ct);
        }
    }
}
