using FluentValidation;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.Delete
{
    public class DeleteTruckScheduledMaintenanceValidator : AbstractValidator<DeleteTruckScheduledMaintenanceCommand>
    {


        public DeleteTruckScheduledMaintenanceValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("TruckScheduledMaintenance ID must be greater than 0.");

        }
    }
}
