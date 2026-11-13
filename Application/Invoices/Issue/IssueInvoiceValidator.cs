using Domain.BillingStatements;
using Domain.Clients;
using Domain.Invoices;
using Domain.Trips;
using FluentValidation;

namespace Application.Invoices.Issue
{
    public class IssueInvoiceValidator : AbstractValidator<IssueInvoiceCommand>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IClientRepository _clientRepository;
        private readonly IBillingStatementRepository _billingStatementRepository;
        private readonly ITripRepository _tripRepository;

        public IssueInvoiceValidator(IInvoiceRepository repository, IClientRepository clientRepository, IBillingStatementRepository billingStatementRepository, ITripRepository tripRepository)
        {
            _repository = repository;
            _clientRepository = clientRepository;
            _billingStatementRepository = billingStatementRepository;
            _tripRepository = tripRepository;

            RuleFor(x => x.Number)
                .NotEmpty()
                .MaximumLength(30)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByNumberAsync(v, null))
                .WithMessage(x => $"A Invoice with Number '{x.Number}' already exists.");

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"The Client record {x.ClientId} does not exist.");

            RuleFor(x => x)
                .Must(x => x.BillingStatementIds.Count > 0 || x.TripIds.Count > 0)
                .WithMessage("Select at least one BillingStatement or Trip to invoice.");

            RuleForEach(x => x.BillingStatementIds).CustomAsync(async (id, context, ct) =>
            {
                var current = await _billingStatementRepository.GetBillingStatementByIdAsync(id);
                if (current == null)
                {
                    context.AddFailure($"The BillingStatement record {id} does not exist.");
                }
                else if (current.ClientId != context.InstanceToValidate.ClientId)
                {
                    context.AddFailure($"The BillingStatement record {id} belongs to another Client.");
                }
                else if (current.InvoiceId.HasValue)
                {
                    context.AddFailure($"The BillingStatement record {id} already has an Invoice.");
                }
            });

            RuleForEach(x => x.TripIds).CustomAsync(async (id, context, ct) =>
            {
                var current = await _tripRepository.GetTripByIdAsync(id);
                if (current == null)
                {
                    context.AddFailure($"The Trip record {id} does not exist.");
                }
                else if (current.ClientId != context.InstanceToValidate.ClientId)
                {
                    context.AddFailure($"The Trip record {id} belongs to another Client.");
                }
                else if (current.InvoiceId.HasValue)
                {
                    context.AddFailure($"The Trip record {id} already has an Invoice.");
                }
                else if (current.BillingStatementId.HasValue)
                {
                    context.AddFailure($"The Trip record {id} belongs to a BillingStatement; invoice the BillingStatement instead.");
                }
            });
        }
    }
}
