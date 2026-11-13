using Domain.Users;
using Microsoft.AspNetCore.Identity;
using Domain.Roles;
using Domain.UserRoles;

namespace ApiPanelRodriguezZapata.Services
{
    public static class UserBootstrap
    {
        public static async Task RunAsync(IServiceProvider services, string[] args)
        {
            if (args.Length < 4)
            {
                Console.WriteLine("Use: dotnet run -- --create-user <email> \"<first names>\" \"<last names>\" [role name]");
                return;
            }

            var email = args[1].Trim().ToLowerInvariant();
            var firstName = args[2].Trim();
            var lastName = args[3].Trim();
            var roleName = args.Length > 4 ? args[4] : "Administrador";

            var password = Environment.GetEnvironmentVariable("PANEL_PASSWORD") ?? ReadPassword("Password: ");
            if (Environment.GetEnvironmentVariable("PANEL_PASSWORD") == null && password != ReadPassword("Repeat it: "))
            {
                Console.WriteLine("The passwords do not match. Nothing was changed.");
                return;
            }
            if (password.Length < 8 || string.Equals(password, email, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("The password needs at least 8 characters and cannot be the email. Nothing was changed.");
                return;
            }

            using var scope = services.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var userRoles = scope.ServiceProvider.GetRequiredService<IUserRoleRepository>();
            var role = (await scope.ServiceProvider.GetRequiredService<IRoleRepository>().GetAllRolesAsync()).FirstOrDefault(x => x.Name == roleName);
            if (role == null)
            {
                Console.WriteLine($"The role '{roleName}' does not exist. Nothing was changed.");
                return;
            }
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

            var user = await repository.GetUserByEmailAsync(email);
            if (user == null)
            {
                user = new User { Email = email, FirstName = firstName, LastName = lastName, PasswordHash = "", IsActive = true, CreatedDate = DateTime.UtcNow };
                user.PasswordHash = hasher.HashPassword(user, password);
                await repository.AddUserAsync(user);
                await userRoles.AddUserRoleAsync(new UserRole { UserId = user.Id, RoleId = role.Id, CreatedDate = DateTime.UtcNow });
                Console.WriteLine($"Account '{email}' created as {role.Name}.");
            }
            else
            {
                user.PasswordHash = hasher.HashPassword(user, password);
                user.TokenVersion++;
                user.IsActive = true;
                user.FailedLoginAttempts = 0;
                user.LockoutEnd = null;
                user.ModifiedDate = DateTime.UtcNow;
                await repository.UpdateUserAsync(user);
                Console.WriteLine($"Password of '{email}' changed.");
            }
        }

        private static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            var chars = new List<char>();
            while (true)
            {
                var key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return new string(chars.ToArray());
                }
                if (key.Key == ConsoleKey.Backspace && chars.Count > 0)
                {
                    chars.RemoveAt(chars.Count - 1);
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    chars.Add(key.KeyChar);
                }
            }
        }
    }
}
