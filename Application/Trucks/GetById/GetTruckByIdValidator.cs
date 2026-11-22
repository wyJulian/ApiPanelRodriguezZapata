using FluentValidation;
using Domain.Trucks;

namespace Application.Trucks.GetById
{
    public class GetTruckByIdValidator : AbstractValidator<GetTruckByIdQuery>
    {
        public GetTruckByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
