using System.Net;
using System.Text.RegularExpressions;
using Application.IServices;

namespace ApiPanelRodriguezZapata.Services
{
    public sealed partial class EmailService : IEmailService
    {
        private readonly IEmailSender _sender;
        private readonly string _folder = Path.Combine(AppContext.BaseDirectory, "EmailTemplates");

        public EmailService(IEmailSender sender)
        {
            _sender = sender;
        }

        [GeneratedRegex(@"^[A-Za-z0-9_-]+$")]
        private static partial Regex TemplateName();

        [GeneratedRegex(@"\{\{(\w+)\}\}")]
        private static partial Regex Marker();

        public async Task SendAsync(string to, string subject, string template, IReadOnlyDictionary<string, string> values)
        {
            if (!TemplateName().IsMatch(template))
            {
                throw new ArgumentException("The email template name is not valid.", nameof(template));
            }

            var path = Path.Combine(_folder, template + ".html");
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"The email template '{template}' was not found.", path);
            }

            var html = await File.ReadAllTextAsync(path);
            var body = Marker().Replace(html, match =>
            {
                var key = match.Groups[1].Value;
                if (!values.TryGetValue(key, out var value))
                {
                    throw new InvalidOperationException($"The email template '{template}' needs the value '{key}'.");
                }

                return WebUtility.HtmlEncode(value);
            });

            await _sender.SendAsync(new EmailMessage
            {
                To = to,
                Subject = subject.ReplaceLineEndings(" ").Trim(),
                HtmlBody = body
            });
        }
    }
}
