using Domain.Trucks;
using FluentValidation;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.Update
{
    public class UpdateTruckScheduledMaintenanceValidator : AbstractValidator<UpdateTruckScheduledMaintenanceCommand>
    {
        private readonly ITruckRepository _truckRepository;

        public UpdateTruckScheduledMaintenanceValidator(ITruckRepository truckRepository)
        {
            _truckRepository = truckRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("TruckScheduledMaintenance ID must be greater than 0.");

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"The Truck record {x.TruckId} does not exist.");

            RuleFor(x => x.Activity)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.IntervalKm)
                .GreaterThanOrEqualTo(0)
                .When(x => x.IntervalKm.HasValue);

            RuleFor(x => x.LastKm)
                .GreaterThanOrEqualTo(0)
                .When(x => x.LastKm.HasValue);

            RuleFor(x => x.NextKm)
                .GreaterThanOrEqualTo(0)
                .When(x => x.NextKm.HasValue);

            RuleFor(x => x.Notes)
                .MaximumLength(500);
        }
    }
}
