using Domain.Clients;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;
using Domain.BillingStatements;

namespace Application.BillingStatements.Compose
{
    public class ComposeBillingStatementValidator : AbstractValidator<ComposeBillingStatementCommand>
    {
        private readonly IClientRepository _clientRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly IWorksiteRepository _worksiteRepository;

        public ComposeBillingStatementValidator(IClientRepository clientRepository, ITruckRepository truckRepository, IWorksiteRepository worksiteRepository)
        {
            _clientRepository = clientRepository;
            _truckRepository = truckRepository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"The Client record {x.ClientId} does not exist.");

            RuleFor(x => x.ToDate)
                .GreaterThanOrEqualTo(x => x.FromDate)
                .When(x => x.FromDate.HasValue && x.ToDate.HasValue);

            RuleFor(x => x.Trips)
                .NotEmpty()
                .WithMessage("The BillingStatement must have at least one Trip.");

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
