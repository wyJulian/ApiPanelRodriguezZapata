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
                .WithMessage(x => $"Ya existe una factura con el número '{x.Number}'.");

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró el cliente (código {x.ClientId}).");

            RuleFor(x => x)
                .Must(x => x.BillingStatementIds.Count > 0 || x.TripIds.Count > 0)
                .WithMessage("Elige al menos una relación o un viaje para facturar.");

            RuleForEach(x => x.BillingStatementIds).CustomAsync(async (id, context, ct) =>
            {
                var current = await _billingStatementRepository.GetBillingStatementByIdAsync(id);
                if (current == null)
                {
                    context.AddFailure($"No se encontró la relación (código {id}).");
                }
                else if (current.ClientId != context.InstanceToValidate.ClientId)
                {
                    context.AddFailure($"La relación {id} es de otro cliente.");
                }
                else if (current.InvoiceId.HasValue)
                {
                    context.AddFailure($"La relación {id} ya tiene factura.");
                }
            });

            RuleForEach(x => x.TripIds).CustomAsync(async (id, context, ct) =>
            {
                var current = await _tripRepository.GetTripByIdAsync(id);
                if (current == null)
                {
                    context.AddFailure($"No se encontró el viaje (código {id}).");
                }
                else if (current.ClientId != context.InstanceToValidate.ClientId)
                {
                    context.AddFailure($"El viaje {id} es de otro cliente.");
                }
                else if (current.InvoiceId.HasValue)
                {
                    context.AddFailure($"El viaje {id} ya tiene factura.");
                }
                else if (current.BillingStatementId.HasValue)
                {
                    context.AddFailure($"El viaje {id} está en una relación; factura la relación.");
                }
            });
        }
    }
}
