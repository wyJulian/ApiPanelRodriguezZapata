using FluentValidation;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.GetById
{
    public class GetTruckScheduledMaintenanceByIdValidator : AbstractValidator<GetTruckScheduledMaintenanceByIdQuery>
    {
        public GetTruckScheduledMaintenanceByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("TruckScheduledMaintenance ID must be greater than 0.");
        }
    }
}
