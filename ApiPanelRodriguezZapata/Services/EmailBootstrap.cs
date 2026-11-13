using System.Net.Mail;
using Application.IServices;

namespace ApiPanelRodriguezZapata.Services
{
    public static class EmailBootstrap
    {
        public static async Task RunAsync(IServiceProvider services, string[] args)
        {
            if (args.Length < 2 || !MailAddress.TryCreate(args[1].Trim(), out var to))
            {
                Console.WriteLine("Use: dotnet run -- --send-test-email <email>");
                return;
            }

            using var scope = services.CreateScope();
            var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>().GetType().Name;
            var email = scope.ServiceProvider.GetRequiredService<IEmailService>();

            try
            {
                await email.SendAsync(to.Address, "Correo de prueba", "TestEmail", new Dictionary<string, string>
                {
                    ["sentAt"] = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
                });
                Console.WriteLine($"Done with {sender}: test email for {to.Address}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"The email could not be sent with {sender}: {ex.Message}");
            }
        }
    }
}
