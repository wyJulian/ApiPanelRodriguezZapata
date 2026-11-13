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
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("User ID must be greater than 0.");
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

            RuleFor(x => x.IsActive).Equal(true).When(x => x.Id == x.CurrentUserId).WithMessage("You cannot deactivate your own account.");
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
                    context.AddFailure(nameof(cmd.RoleIds), "You cannot remove the Administrator role from your own account.");
                }
            });
        }
    }
}
