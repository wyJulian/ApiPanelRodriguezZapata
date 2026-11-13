using Domain.Roles;
using FluentValidation;

namespace Application.Roles.Update
{
    public class UpdateRoleValidator : AbstractValidator<UpdateRoleCommand>
    {
        public UpdateRoleValidator(IRoleRepository repository)
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Role ID must be greater than 0.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await repository.GetRoleByIdAsync(id);
                if (current != null && current.IsSystem)
                {
                    context.AddFailure("The Administrator role cannot be modified.");
                }
            });

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100)
                .MustAsync(async (cmd, value, ct) => !await repository.ExistsByNameAsync(value.Trim(), cmd.Id))
                .WithMessage(x => $"A Role with Name '{x.Name}' already exists.");
        }
    }
}
