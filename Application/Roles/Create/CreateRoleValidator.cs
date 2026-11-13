using Domain.Roles;
using FluentValidation;

namespace Application.Roles.Create
{
    public class CreateRoleValidator : AbstractValidator<CreateRoleCommand>
    {
        public CreateRoleValidator(IRoleRepository repository)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100)
                .MustAsync(async (value, ct) => !await repository.ExistsByNameAsync(value.Trim()))
                .WithMessage(x => $"A Role with Name '{x.Name}' already exists.");
        }
    }
}
