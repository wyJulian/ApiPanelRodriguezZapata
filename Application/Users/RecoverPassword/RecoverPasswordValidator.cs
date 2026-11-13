using FluentValidation;

namespace Application.Users.RecoverPassword
{
    public class RecoverPasswordValidator : AbstractValidator<RecoverPasswordCommand>
    {
        public RecoverPasswordValidator()
        {
            RuleFor(x => x.Token).NotEmpty().MaximumLength(2000);
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).WithMessage("The password must have at least 8 characters.").MaximumLength(100);
        }
    }
}
