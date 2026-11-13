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
        private readonly IWorksiteRepository _worksiteRepository;

        public RecomposeBillingStatementValidator(IBillingStatementRepository repository, ITripRepository tripRepository, ITruckRepository truckRepository, IWorksiteRepository worksiteRepository)
        {
            _repository = repository;
            _tripRepository = tripRepository;
            _truckRepository = truckRepository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatement ID must be greater than 0.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetBillingStatementByIdAsync(id);
                if (current != null && current.InvoiceId.HasValue)
                {
                    context.AddFailure("Cannot modify: this BillingStatement is already linked (InvoiceId).");
                }
            });

            RuleFor(x => x.ToDate)
                .GreaterThanOrEqualTo(x => x.FromDate)
                .When(x => x.FromDate.HasValue && x.ToDate.HasValue);

            RuleFor(x => x.Trips)
                .NotEmpty()
                .WithMessage("The BillingStatement must have at least one Trip.");

            RuleFor(x => x.Trips).CustomAsync(async (trips, context, ct) =>
            {
                var ids = trips.Where(t => t.Id.HasValue).Select(t => t.Id!.Value).ToList();
                if (ids.Count == 0)
                {
                    return;
                }

                if (ids.Distinct().Count() != ids.Count)
                {
                    context.AddFailure("A Trip cannot appear twice in the BillingStatement.");
                    return;
                }

                var own = (await _tripRepository.GetAllTripsAsync(billingStatementId: context.InstanceToValidate.Id)).Select(t => t.Id).ToHashSet();
                foreach (var id in ids.Where(id => !own.Contains(id)))
                {
                    context.AddFailure($"The Trip record {id} does not belong to this BillingStatement.");
                }
            });

            RuleForEach(x => x.Trips).ChildRules(trip =>
            {
                trip.RuleFor(t => t.TruckId)
                    .GreaterThan(0)
                    .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                    .WithMessage(t => $"The Truck record {t.TruckId} does not exist.");

                trip.RuleFor(t => t.WorksiteId)
                    .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id!.Value) != null)
                    .WithMessage(t => $"The Worksite record {t.WorksiteId} does not exist.")
                    .When(t => t.WorksiteId.HasValue);

                trip.RuleFor(t => t.Type)
                    .Must(v => new[] { "material", "dump" }.Contains(v))
                    .WithMessage("Type must be one of: material, dump.");

                trip.RuleFor(t => t.ReceiptNumber)
                    .MaximumLength(50);

                trip.RuleFor(t => t.DispatchNote)
                    .MaximumLength(50);

                trip.RuleFor(t => t.Material)
                    .NotEmpty()
                    .MaximumLength(100);

                trip.RuleFor(t => t.VolumeM3)
                    .GreaterThan(0);

                trip.RuleFor(t => t.PricePerM3)
                    .GreaterThan(0);
            });
        }
    }
}
