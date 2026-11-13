using Domain.Users;
using FluentValidation;
using Domain.Roles;

namespace Application.Users.Create
{
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserValidator(IUserRepository repository, IRoleRepository roleRepository)
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(150)
                .EmailAddress().WithMessage("The email is not valid.")
                .MustAsync(async (value, ct) => !await repository.ExistsByEmailAsync(value.Trim().ToLowerInvariant()))
                .WithMessage(x => $"The email '{x.Email}' is already registered.");

            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.MiddleName).MaximumLength(100);
            RuleFor(x => x.SecondLastName).MaximumLength(100);
            RuleFor(x => x.PhoneNumber).MaximumLength(30).Matches(@"^\+?[0-9][0-9 ()\-]{5,28}$").WithMessage("The phone number is not valid.").When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

            RuleFor(x => x.RoleIds)
                .NotEmpty()
                .WithMessage("Select at least one role.");

            RuleForEach(x => x.RoleIds)
                .MustAsync(async (id, ct) => await roleRepository.GetRoleByIdAsync(id) != null)
                .WithMessage("The Role record {PropertyValue} does not exist.");

            RuleFor(x => x.Password)
                .NotEmpty().MinimumLength(8).WithMessage("The password must have at least 8 characters.").MaximumLength(100)
                .Must((cmd, password) => !string.Equals(password, cmd.Email, StringComparison.OrdinalIgnoreCase))
                .WithMessage("The password cannot be the same as the email.");
        }
    }
}
