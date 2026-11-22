using FluentValidation;
using Domain.TruckTires;

namespace Application.TruckTires.GetById
{
    public class GetTruckTireByIdValidator : AbstractValidator<GetTruckTireByIdQuery>
    {
        public GetTruckTireByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
