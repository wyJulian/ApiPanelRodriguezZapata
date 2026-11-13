using FluentValidation;

namespace Application.Users.ChangePassword
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword).NotEmpty();
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).WithMessage("The password must have at least 8 characters.").MaximumLength(100);
        }
    }
}
