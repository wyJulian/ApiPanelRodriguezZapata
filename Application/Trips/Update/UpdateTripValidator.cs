using Domain.BillingStatements;
using Domain.Clients;
using Domain.Invoices;
using Domain.Trips;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;

namespace Application.Trips.Update
{
    public class UpdateTripValidator : AbstractValidator<UpdateTripCommand>
    {
        private readonly ITripRepository _repository;
        private readonly ITruckRepository _truckRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IWorksiteRepository _worksiteRepository;
        private readonly IBillingStatementRepository _billingStatementRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public UpdateTripValidator(ITripRepository repository, ITruckRepository truckRepository, IClientRepository clientRepository, IWorksiteRepository worksiteRepository, IBillingStatementRepository billingStatementRepository, IInvoiceRepository invoiceRepository)
        {
            _repository = repository;
            _truckRepository = truckRepository;
            _clientRepository = clientRepository;
            _worksiteRepository = worksiteRepository;
            _billingStatementRepository = billingStatementRepository;
            _invoiceRepository = invoiceRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Trip ID must be greater than 0.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetTripByIdAsync(id);
                if (current != null && (current.BillingStatementId.HasValue || current.InvoiceId.HasValue))
                {
                    context.AddFailure("Cannot modify: this Trip is already linked (BillingStatementId / InvoiceId).");
                }
            });

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"The Truck record {x.TruckId} does not exist.");

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"The Client record {x.ClientId} does not exist.");

            RuleFor(x => x.WorksiteId)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Worksite record {x.WorksiteId} does not exist.")
                .When(x => x.WorksiteId.HasValue);

            RuleFor(x => x.BillingStatementId)
                .MustAsync(async (id, ct) => await _billingStatementRepository.GetBillingStatementByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The BillingStatement record {x.BillingStatementId} does not exist.")
                .When(x => x.BillingStatementId.HasValue);

            RuleFor(x => x.InvoiceId)
                .MustAsync(async (id, ct) => await _invoiceRepository.GetInvoiceByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Invoice record {x.InvoiceId} does not exist.")
                .When(x => x.InvoiceId.HasValue);

            RuleFor(x => x.Type)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Type)
                .Must(v => new[] { "material", "dump" }.Contains(v))
                .WithMessage("Type must be one of: material, dump.");

            RuleFor(x => x.ReceiptNumber)
                .MaximumLength(50);

            RuleFor(x => x.DispatchNote)
                .MaximumLength(50);

            RuleFor(x => x.Material)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.VolumeM3)
                .GreaterThan(0);

            RuleFor(x => x.PricePerM3)
                .GreaterThan(0);
        }
    }
}
