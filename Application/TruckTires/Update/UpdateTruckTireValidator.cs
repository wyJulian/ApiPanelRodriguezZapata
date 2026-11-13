using Domain.Trucks;
using FluentValidation;
using Domain.TruckTires;

namespace Application.TruckTires.Update
{
    public class UpdateTruckTireValidator : AbstractValidator<UpdateTruckTireCommand>
    {
        private readonly ITruckRepository _truckRepository;

        public UpdateTruckTireValidator(ITruckRepository truckRepository)
        {
            _truckRepository = truckRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("TruckTire ID must be greater than 0.");

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"The Truck record {x.TruckId} does not exist.");

            RuleFor(x => x.Position)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Brand)
                .MaximumLength(100);

            RuleFor(x => x.TreadDepthMm)
                .GreaterThanOrEqualTo(0)
                .When(x => x.TreadDepthMm.HasValue);

            RuleFor(x => x.PressurePsi)
                .GreaterThanOrEqualTo(0)
                .When(x => x.PressurePsi.HasValue);

            RuleFor(x => x.Condition)
                .MaximumLength(1);

            RuleFor(x => x.Condition)
                .Must(v => new[] { "G", "F", "P" }.Contains(v))
                .WithMessage("Condition must be one of: G, F, P.")
                .When(x => !string.IsNullOrEmpty(x.Condition));

            RuleFor(x => x.Notes)
                .MaximumLength(300);
        }
    }
}
