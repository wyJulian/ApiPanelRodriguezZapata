using Domain.Invoices;
using FluentValidation;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Update
{
    public class UpdateInvoicePaymentValidator : AbstractValidator<UpdateInvoicePaymentCommand>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IInvoicePaymentRepository _paymentRepository;

        public UpdateInvoicePaymentValidator(IInvoiceRepository invoiceRepository, IInvoicePaymentRepository paymentRepository)
        {
            _invoiceRepository = invoiceRepository;
            _paymentRepository = paymentRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("InvoicePayment ID must be greater than 0.");

            RuleFor(x => x.InvoiceId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _invoiceRepository.GetInvoiceByIdAsync(id) != null)
                .WithMessage(x => $"The Invoice record {x.InvoiceId} does not exist.");

            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.Amount)
                .MustAsync(async (cmd, amount, ct) =>
                {
                    var current = await _paymentRepository.GetInvoicePaymentByIdAsync(cmd.Id);
                    if (current == null)
                    {
                        return true;
                    }

                    var invoice = await _invoiceRepository.GetInvoiceByIdAsync(current.InvoiceId);
                    var paid = (await _paymentRepository.GetAllInvoicePaymentsAsync(current.InvoiceId)).Where(x => x.Id != cmd.Id).Sum(x => x.Amount);
                    return invoice == null || amount <= invoice.Amount - paid;
                })
                .WithMessage("The payment exceeds the Invoice balance.");

            RuleFor(x => x.Note)
                .MaximumLength(300);

            RuleFor(x => x.RecordedBy)
                .MaximumLength(100);
        }
    }
}
