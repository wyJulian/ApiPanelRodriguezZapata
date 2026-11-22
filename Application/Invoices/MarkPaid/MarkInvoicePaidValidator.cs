using Domain.Invoices;
using FluentValidation;

namespace Application.Invoices.MarkPaid
{
    public class MarkInvoicePaidValidator : AbstractValidator<MarkInvoicePaidCommand>
    {
        private readonly IInvoiceRepository _repository;

        public MarkInvoicePaidValidator(IInvoiceRepository repository)
        {
            _repository = repository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.RecordedBy)
                .MaximumLength(100);

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetInvoiceByIdAsync(id);
                if (current == null)
                {
                    context.AddFailure($"No se encontró la factura (código {id}).");
                }
                else if (current.Status == "paid")
                {
                    context.AddFailure("La factura ya está pagada.");
                }
            });
        }
    }
}
