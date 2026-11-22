using FluentValidation;

namespace Application.Clients.GetById
{
    public class GetClientByIdValidator : AbstractValidator<GetClientByIdQuery>
    {
        public GetClientByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
