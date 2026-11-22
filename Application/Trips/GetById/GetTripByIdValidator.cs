using FluentValidation;

namespace Application.Trips.GetById
{
    public class GetTripByIdValidator : AbstractValidator<GetTripByIdQuery>
    {
        public GetTripByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
