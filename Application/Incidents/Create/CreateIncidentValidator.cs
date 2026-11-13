using Domain.Incidents;
using Domain.Trucks;
using FluentValidation;

namespace Application.Incidents.Create
{
    public class CreateIncidentValidator : AbstractValidator<CreateIncidentCommand>
    {
        private readonly ITruckRepository _truckRepository;

        public CreateIncidentValidator(ITruckRepository truckRepository)
        {
            _truckRepository = truckRepository;

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"The Truck record {x.TruckId} does not exist.");

            RuleFor(x => x.Text)
                .NotEmpty()
                .MaximumLength(1000);

            RuleFor(x => x.ReportedBy)
                .MaximumLength(100);
        }
    }
}
