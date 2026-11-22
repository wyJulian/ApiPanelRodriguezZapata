using Domain.Trucks;
using FluentValidation;

namespace Application.TruckTires.Create
{
    public class CreateTruckTireValidator : AbstractValidator<CreateTruckTireCommand>
    {
        private readonly ITruckRepository _truckRepository;

        public CreateTruckTireValidator(ITruckRepository truckRepository)
        {
            _truckRepository = truckRepository;

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró la volqueta (código {x.TruckId}).");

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
                .WithMessage("La condición debe ser G, F o P.")
                .When(x => !string.IsNullOrEmpty(x.Condition));

            RuleFor(x => x.Notes)
                .MaximumLength(300);
        }
    }
}
