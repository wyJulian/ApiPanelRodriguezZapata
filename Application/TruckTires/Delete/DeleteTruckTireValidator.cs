using FluentValidation;
using Domain.TruckTires;

namespace Application.TruckTires.Delete
{
    public class DeleteTruckTireValidator : AbstractValidator<DeleteTruckTireCommand>
    {


        public DeleteTruckTireValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
