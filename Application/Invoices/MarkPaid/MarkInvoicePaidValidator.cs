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

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Invoice ID must be greater than 0.");

            RuleFor(x => x.RecordedBy)
                .MaximumLength(100);

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetInvoiceByIdAsync(id);
                if (current == null)
                {
                    context.AddFailure($"The Invoice record {id} does not exist.");
                }
                else if (current.Status == "paid")
                {
                    context.AddFailure("The Invoice is already paid.");
                }
            });
        }
    }
}
