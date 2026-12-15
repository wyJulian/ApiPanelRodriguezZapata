using Domain.Users;
using FluentValidation;
using Domain.Roles;
using Domain.UserRoles;

namespace Application.Users.Update
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserValidator(IRoleRepository roleRepository, IUserRoleRepository userRoleRepository)
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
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

            RuleFor(x => x.IsActive).Equal(true).When(x => x.Id == x.CurrentUserId).WithMessage("No puedes desactivar tu propia cuenta.");
            RuleFor(x => x).CustomAsync(async (cmd, context, ct) =>
            {
                if ((await userRoleRepository.GetAccessByUserIdAsync(cmd.CurrentUserId)).IsAdmin)
                {
                    return;
                }

                var roles = await roleRepository.GetAllRolesAsync();
                var current = await userRoleRepository.GetAllUserRolesAsync(cmd.Id);
                if (roles.Any(x => x.IsSystem && cmd.RoleIds.Contains(x.Id)) || current.Any(x => x.IsSystem))
                {
                    context.AddFailure(nameof(cmd.RoleIds), "Solo un administrador puede asignar o quitar el rol Administrador.");
                }
            });
            RuleFor(x => x).CustomAsync(async (cmd, context, ct) =>
            {
                if (cmd.Id != cmd.CurrentUserId)
                {
                    return;
                }

                var current = await userRoleRepository.GetAllUserRolesAsync(cmd.Id);
                if (!current.Any(x => x.IsSystem))
                {
                    return;
                }

                var roles = await roleRepository.GetAllRolesAsync();
                if (!roles.Any(x => x.IsSystem && cmd.RoleIds.Contains(x.Id)))
                {
                    context.AddFailure(nameof(cmd.RoleIds), "No puedes quitarte el rol Administrador de tu propia cuenta.");
                }
            });
        }
    }
}
