using FluentValidation;

namespace Application.Users.Login
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Password).NotEmpty().MaximumLength(100);
        }
    }
}
