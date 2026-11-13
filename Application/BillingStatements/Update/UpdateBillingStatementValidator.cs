using Domain.BillingStatements;
using Domain.Clients;
using Domain.Invoices;
using FluentValidation;

namespace Application.BillingStatements.Update
{
    public class UpdateBillingStatementValidator : AbstractValidator<UpdateBillingStatementCommand>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly IClientRepository _clientRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public UpdateBillingStatementValidator(IBillingStatementRepository repository, IClientRepository clientRepository, IInvoiceRepository invoiceRepository)
        {
            _repository = repository;
            _clientRepository = clientRepository;
            _invoiceRepository = invoiceRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatement ID must be greater than 0.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetBillingStatementByIdAsync(id);
                if (current != null && (current.InvoiceId.HasValue))
                {
                    context.AddFailure("Cannot modify: this BillingStatement is already linked (InvoiceId).");
                }
            });

            RuleFor(x => x.Number)
                .GreaterThan(0);

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"The Client record {x.ClientId} does not exist.");

            RuleFor(x => x.InvoiceId)
                .MustAsync(async (id, ct) => await _invoiceRepository.GetInvoiceByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Invoice record {x.InvoiceId} does not exist.")
                .When(x => x.InvoiceId.HasValue);

            RuleFor(x => x.Number)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByClientIdAndNumberAsync(cmd.ClientId, cmd.Number, cmd.Id))
                .WithMessage("A BillingStatement with the same ClientId + Number already exists.");
        }
    }
}
