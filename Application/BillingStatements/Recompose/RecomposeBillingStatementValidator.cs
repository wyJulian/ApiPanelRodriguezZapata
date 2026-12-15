using Domain.BillingStatements;
using Domain.Trips;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;

namespace Application.BillingStatements.Recompose
{
    public class RecomposeBillingStatementValidator : AbstractValidator<RecomposeBillingStatementCommand>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly ITripRepository _tripRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly ITripCalculator _calculator;
        private readonly IWorksiteRepository _worksiteRepository;

        public RecomposeBillingStatementValidator(IBillingStatementRepository repository, ITripRepository tripRepository, ITruckRepository truckRepository, IWorksiteRepository worksiteRepository, ITripCalculator calculator)
        {
            _repository = repository;
            _tripRepository = tripRepository;
            _truckRepository = truckRepository;
            _calculator = calculator;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetBillingStatementByIdAsync(id);
                if (current != null && current.InvoiceId.HasValue)
                {
                    context.AddFailure("No se puede modificar: la relación ya tiene una factura.");
                }
            });

            RuleFor(x => x.Trips)
                .NotEmpty()
                .WithMessage("La relación debe tener al menos un viaje.");

            RuleFor(x => x.Trips).CustomAsync(async (trips, context, ct) =>
            {
                var ids = trips.Where(t => t.Id.HasValue).Select(t => t.Id!.Value).ToList();
                if (ids.Count == 0)
                {
                    return;
                }

                if (ids.Distinct().Count() != ids.Count)
                {
                    context.AddFailure("Un viaje no puede repetirse en la relación.");
                    return;
                }

                var own = (await _tripRepository.GetAllTripsAsync(billingStatementId: context.InstanceToValidate.Id)).Select(t => t.Id).ToHashSet();
                foreach (var id in ids.Where(id => !own.Contains(id)))
                {
                    context.AddFailure($"El viaje {id} no pertenece a esta relación.");
                }
            });

            RuleForEach(x => x.Trips).ChildRules(trip =>
            {
                trip.RuleFor(t => t.TruckId)
                    .GreaterThan(0)
                    .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                    .WithMessage(t => $"No se encontró la volqueta (código {t.TruckId}).");

                trip.RuleFor(t => t.WorksiteId)
                    .NotNull()
                    .WithMessage("La obra es obligatoria.");

                trip.RuleFor(t => t.WorksiteId)
                    .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id!.Value) != null)
                    .WithMessage(t => $"No se encontró la obra (código {t.WorksiteId}).")
                    .When(t => t.WorksiteId.HasValue);

                trip.RuleFor(t => t.Type)
                    .Must(v => new[] { "material", "dump" }.Contains(v))
                    .WithMessage("El tipo debe ser material o botadero.");

                trip.RuleFor(t => t.ReceiptNumber)
                    .MaximumLength(50);

                trip.RuleFor(t => t.DispatchNote)
                    .MaximumLength(50);

                trip.RuleFor(t => t.Material)
                    .NotEmpty()
                    .MaximumLength(100);

                trip.RuleFor(t => t.Unit)
                    .Must(v => new[] { "m3", "ton" }.Contains(v))
                    .WithMessage("La unidad debe ser m³ o toneladas.");

                trip.RuleFor(t => t.Quantity)
                    .GreaterThan(0);

                trip.RuleFor(t => t.Km)
                    .GreaterThan(0)
                    .When(t => t.Km.HasValue);

                trip.RuleFor(t => t.PricePerM3)
                    .GreaterThanOrEqualTo(0);

                trip.RuleFor(t => t.TripValue)
                    .GreaterThanOrEqualTo(0);

                trip.RuleFor(t => t).CustomAsync(async (t, context, ct) =>
                {
                    var calculation = await _calculator.CalculateAsync(t.WorksiteId!.Value, t.Material, t.Unit, t.Quantity, t.Km, t.PricePerM3, t.TripValue);
                    if (calculation.Error != null)
                    {
                        context.AddFailure(calculation.Error);
                    }
                })
                .When(t => t.WorksiteId.HasValue && t.Quantity > 0 && !string.IsNullOrWhiteSpace(t.Material) && new[] { "m3", "ton" }.Contains(t.Unit) && (!t.Km.HasValue || t.Km > 0));
            });
        }
    }
}
