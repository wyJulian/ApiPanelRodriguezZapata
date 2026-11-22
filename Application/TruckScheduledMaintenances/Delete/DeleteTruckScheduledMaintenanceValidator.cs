using FluentValidation;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.Delete
{
    public class DeleteTruckScheduledMaintenanceValidator : AbstractValidator<DeleteTruckScheduledMaintenanceCommand>
    {


        public DeleteTruckScheduledMaintenanceValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
