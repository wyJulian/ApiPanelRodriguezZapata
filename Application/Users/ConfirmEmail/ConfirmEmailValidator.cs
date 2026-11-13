using FluentValidation;

namespace Application.Users.ConfirmEmail
{
    public class ConfirmEmailValidator : AbstractValidator<ConfirmEmailCommand>
    {
        public ConfirmEmailValidator()
        {
            RuleFor(x => x.CurrentUserId).GreaterThan(0);
            RuleFor(x => x.Token).NotEmpty().MaximumLength(2000);
        }
    }
}
