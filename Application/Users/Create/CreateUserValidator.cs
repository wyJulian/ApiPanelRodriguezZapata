using Domain.Users;
using FluentValidation;
using Domain.Roles;
using Domain.UserRoles;

namespace Application.Users.Create
{
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserValidator(IUserRepository repository, IRoleRepository roleRepository, IUserRoleRepository userRoleRepository)
        {
            RuleFor(x => x).CustomAsync(async (cmd, context, ct) =>
            {
                var roles = await roleRepository.GetAllRolesAsync();
                if (!roles.Any(x => x.IsSystem && cmd.RoleIds.Contains(x.Id)))
                {
                    return;
                }

                if (!(await userRoleRepository.GetAccessByUserIdAsync(cmd.CurrentUserId)).IsAdmin)
                {
                    context.AddFailure(nameof(cmd.RoleIds), "Solo un administrador puede asignar el rol Administrador.");
                }
            });

            RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(150)
                .EmailAddress().WithMessage("El correo no es válido.")
                .MustAsync(async (value, ct) => !await repository.ExistsByEmailAsync(value.Trim().ToLowerInvariant()))
                .WithMessage(x => $"El correo '{x.Email}' ya está registrado.");

            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.MiddleName).MaximumLength(100);
            RuleFor(x => x.SecondLastName).MaximumLength(100);
            RuleFor(x => x.PhoneNumber).MaximumLength(30).Matches(@"^\+?[0-9][0-9 ()\-]{5,28}$").WithMessage("El teléfono no es válido.").When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

            RuleFor(x => x.RoleIds)
                .NotEmpty()
                .WithMessage("Elige al menos un rol.");

            RuleForEach(x => x.RoleIds)
                .MustAsync(async (id, ct) => await roleRepository.GetRoleByIdAsync(id) != null)
                .WithMessage("No se encontró el rol (código {PropertyValue}).");

            RuleFor(x => x.Password)
                .NotEmpty().MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.").MaximumLength(100)
                .Must((cmd, password) => !string.Equals(password, cmd.Email, StringComparison.OrdinalIgnoreCase))
                .WithMessage("La contraseña no puede ser igual al correo.");
        }
    }
}
