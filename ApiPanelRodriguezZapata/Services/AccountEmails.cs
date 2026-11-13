using System.Collections.Concurrent;
using Application.IServices;
using ApiPanelRodriguezZapata.Settings;
using Domain.Users;
using Microsoft.Extensions.Options;

namespace ApiPanelRodriguezZapata.Services
{
    public sealed class AccountEmails : IAccountEmails
    {
        private const string ConfirmPurpose = "confirm-email";
        private const string RecoveryPurpose = "password-recovery";
        private static readonly TimeSpan ConfirmLifetime = TimeSpan.FromHours(24);
        private static readonly TimeSpan RecoveryLifetime = TimeSpan.FromMinutes(30);
        private static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(1);
        private static readonly ConcurrentDictionary<string, DateTime> LastSent = new();

        private readonly ITokenService _tokens;
        private readonly IServiceScopeFactory _scopes;
        private readonly FrontendSetting _frontend;
        private readonly ILogger<AccountEmails> _logger;

        public AccountEmails(ITokenService tokens, IServiceScopeFactory scopes, IOptions<FrontendSetting> frontend, ILogger<AccountEmails> logger)
        {
            _tokens = tokens;
            _scopes = scopes;
            _frontend = frontend.Value;
            _logger = logger;
        }

        public async Task<EmailSendResult> SendEmailConfirmationAsync(User user)
        {
            if (CoolingDown("confirm", user.Id))
            {
                return EmailSendResult.Cooldown;
            }

            return await DeliverAsync(user.Email, "Confirma tu correo", "ConfirmEmail", ConfirmationValues(user));
        }

        public async Task<EmailSendResult> SendPasswordRecoveryAsync(User user)
        {
            if (CoolingDown("recovery", user.Id))
            {
                return EmailSendResult.Cooldown;
            }

            return await DeliverAsync(user.Email, "Restablece tu contraseña", "ResetPassword", RecoveryValues(user));
        }

        public void QueuePasswordRecovery(User user)
        {
            if (CoolingDown("recovery", user.Id))
            {
                return;
            }

            var email = user.Email;
            var values = RecoveryValues(user);
            _ = Task.Run(() => DeliverAsync(email, "Restablece tu contraseña", "ResetPassword", values));
        }

        public async Task<EmailSendResult> SendPasswordChangedAsync(User user)
        {
            var bogota = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Bogota"));
            var values = new Dictionary<string, string>
            {
                ["name"] = user.FirstName,
                ["when"] = bogota.ToString("dd/MM/yyyy HH:mm")
            };

            return await DeliverAsync(user.Email, "Tu contraseña cambió", "PasswordChanged", values);
        }

        private Dictionary<string, string> ConfirmationValues(User user)
        {
            var token = _tokens.CreateActionToken(user, ConfirmPurpose, ConfirmLifetime);
            return new Dictionary<string, string>
            {
                ["name"] = user.FirstName,
                ["link"] = Link("confirmar-correo", token)
            };
        }

        private Dictionary<string, string> RecoveryValues(User user)
        {
            var token = _tokens.CreateActionToken(user, RecoveryPurpose, RecoveryLifetime);
            return new Dictionary<string, string>
            {
                ["name"] = user.FirstName,
                ["link"] = Link("restablecer", token),
                ["minutes"] = ((int)RecoveryLifetime.TotalMinutes).ToString()
            };
        }

        private string Link(string path, string token) => $"{_frontend.BaseUrl.TrimEnd('/')}/{path}?token={Uri.EscapeDataString(token)}";

        private async Task<EmailSendResult> DeliverAsync(string to, string subject, string template, IReadOnlyDictionary<string, string> values)
        {
            try
            {
                using var scope = _scopes.CreateScope();
                await scope.ServiceProvider.GetRequiredService<IEmailService>().SendAsync(to, subject, template, values);
                return EmailSendResult.Sent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "The {Template} email could not be sent.", template);
                return EmailSendResult.Failed;
            }
        }

        private static bool CoolingDown(string kind, int userId)
        {
            var key = $"{kind}:{userId}";
            var now = DateTime.UtcNow;
            if (LastSent.TryGetValue(key, out var last) && now - last < Cooldown)
            {
                return true;
            }

            LastSent[key] = now;
            return false;
        }
    }
}
