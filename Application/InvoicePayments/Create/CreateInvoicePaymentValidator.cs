using Domain.Invoices;
using FluentValidation;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Create
{
    public class CreateInvoicePaymentValidator : AbstractValidator<CreateInvoicePaymentCommand>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IInvoicePaymentRepository _paymentRepository;

        public CreateInvoicePaymentValidator(IInvoiceRepository invoiceRepository, IInvoicePaymentRepository paymentRepository)
        {
            _invoiceRepository = invoiceRepository;
            _paymentRepository = paymentRepository;

            RuleFor(x => x.InvoiceId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _invoiceRepository.GetInvoiceByIdAsync(id) != null)
                .WithMessage(x => $"The Invoice record {x.InvoiceId} does not exist.");

            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.Amount)
                .MustAsync(async (cmd, amount, ct) =>
                {
                    var invoice = await _invoiceRepository.GetInvoiceByIdAsync(cmd.InvoiceId);
                    if (invoice == null)
                    {
                        return true;
                    }

                    var paid = (await _paymentRepository.GetAllInvoicePaymentsAsync(cmd.InvoiceId)).Sum(x => x.Amount);
                    return amount <= invoice.Amount - paid;
                })
                .WithMessage("The payment exceeds the Invoice balance.");

            RuleFor(x => x.Note)
                .MaximumLength(300);

            RuleFor(x => x.RecordedBy)
                .MaximumLength(100);
        }
    }
}
