using Domain.Clients;
using Domain.Invoices;
using FluentValidation;

namespace Application.Invoices.Update
{
    public class UpdateInvoiceValidator : AbstractValidator<UpdateInvoiceCommand>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IClientRepository _clientRepository;

        public UpdateInvoiceValidator(IInvoiceRepository repository, IClientRepository clientRepository)
        {
            _repository = repository;
            _clientRepository = clientRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Invoice ID must be greater than 0.");

            RuleFor(x => x.Number)
                .NotEmpty()
                .MaximumLength(30)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByNumberAsync(v, cmd.Id))
                .WithMessage(x => $"A Invoice with Number '{x.Number}' already exists.");

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"The Client record {x.ClientId} does not exist.");

            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.Status)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Status)
                .Must(v => new[] { "pending", "paid" }.Contains(v))
                .WithMessage("Status must be one of: pending, paid.");
        }
    }
}
