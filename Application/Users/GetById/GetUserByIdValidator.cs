using FluentValidation;

namespace Application.Users.GetById
{
    public class GetUserByIdValidator : AbstractValidator<GetUserByIdQuery>
    {
        public GetUserByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
