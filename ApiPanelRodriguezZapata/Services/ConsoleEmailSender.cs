using Application.IServices;

namespace ApiPanelRodriguezZapata.Services
{
    public sealed class ConsoleEmailSender : IEmailSender
    {
        private readonly ILogger<ConsoleEmailSender> _logger;

        public ConsoleEmailSender(ILogger<ConsoleEmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendAsync(EmailMessage message)
        {
            _logger.LogInformation("Email not sent (no Email:Password configured). To: {To}. Subject: {Subject}.\n{Body}", message.To, message.Subject, message.HtmlBody);
            return Task.CompletedTask;
        }
    }
}
