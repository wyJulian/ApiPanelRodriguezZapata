using FluentValidation;

namespace Application.Users.RequestEmailConfirmation
{
    public class RequestEmailConfirmationValidator : AbstractValidator<RequestEmailConfirmationCommand>
    {
        public RequestEmailConfirmationValidator()
        {
            RuleFor(x => x.CurrentUserId).GreaterThan(0);
        }
    }
}
