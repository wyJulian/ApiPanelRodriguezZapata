using System.Net;
using System.Net.Mail;
using System.Text;
using Application.IServices;
using ApiPanelRodriguezZapata.Settings;
using Microsoft.Extensions.Options;

namespace ApiPanelRodriguezZapata.Services
{
    public sealed class GmailEmailSender : IEmailSender
    {
        private readonly EmailSetting _setting;

        public GmailEmailSender(IOptions<EmailSetting> setting)
        {
            _setting = setting.Value;
        }

        public async Task SendAsync(EmailMessage message)
        {
            using var mail = new MailMessage
            {
                From = new MailAddress(_setting.User, _setting.FromName, Encoding.UTF8),
                Subject = message.Subject,
                SubjectEncoding = Encoding.UTF8,
                Body = message.HtmlBody,
                BodyEncoding = Encoding.UTF8,
                IsBodyHtml = true
            };
            mail.To.Add(new MailAddress(message.To));

            using var client = new SmtpClient(_setting.Host, _setting.Port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_setting.User, _setting.Password),
                Timeout = 15000
            };

            await client.SendMailAsync(mail);
        }
    }
}
