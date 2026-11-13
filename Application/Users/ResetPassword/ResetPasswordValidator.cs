using FluentValidation;

namespace Application.Users.ResetPassword
{
    public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("User ID must be greater than 0.");
            RuleFor(x => x.Id).NotEqual(x => x.CurrentUserId).WithMessage("Use change-password for your own account.");
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).WithMessage("The password must have at least 8 characters.").MaximumLength(100);
        }
    }
}
