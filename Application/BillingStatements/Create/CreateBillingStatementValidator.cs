using Domain.BillingStatements;
using Domain.Clients;
using Domain.Invoices;
using FluentValidation;

namespace Application.BillingStatements.Create
{
    public class CreateBillingStatementValidator : AbstractValidator<CreateBillingStatementCommand>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly IClientRepository _clientRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public CreateBillingStatementValidator(IBillingStatementRepository repository, IClientRepository clientRepository, IInvoiceRepository invoiceRepository)
        {
            _repository = repository;
            _clientRepository = clientRepository;
            _invoiceRepository = invoiceRepository;

            RuleFor(x => x.Number)
                .GreaterThan(0);

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró el cliente (código {x.ClientId}).");

            RuleFor(x => x.InvoiceId)
                .MustAsync(async (id, ct) => await _invoiceRepository.GetInvoiceByIdAsync(id!.Value) != null)
                .WithMessage(x => $"No se encontró la factura (código {x.InvoiceId}).")
                .When(x => x.InvoiceId.HasValue);

            RuleFor(x => x.Number)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByClientIdAndNumberAsync(cmd.ClientId, cmd.Number, null))
                .WithMessage("Ya existe una relación con ese número para este cliente.");
        }
    }
}
