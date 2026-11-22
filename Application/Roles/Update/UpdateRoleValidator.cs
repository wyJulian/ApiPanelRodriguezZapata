using Domain.Roles;
using FluentValidation;

namespace Application.Roles.Update
{
    public class UpdateRoleValidator : AbstractValidator<UpdateRoleCommand>
    {
        public UpdateRoleValidator(IRoleRepository repository)
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await repository.GetRoleByIdAsync(id);
                if (current != null && current.IsSystem)
                {
                    context.AddFailure("El rol Administrador no se puede modificar.");
                }
            });

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100)
                .MustAsync(async (cmd, value, ct) => !await repository.ExistsByNameAsync(value.Trim(), cmd.Id))
                .WithMessage(x => $"Ya existe un rol con el nombre '{x.Name}'.");
        }
    }
}
