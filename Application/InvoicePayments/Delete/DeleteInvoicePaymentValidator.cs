using FluentValidation;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Delete
{
    public class DeleteInvoicePaymentValidator : AbstractValidator<DeleteInvoicePaymentCommand>
    {


        public DeleteInvoicePaymentValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("InvoicePayment ID must be greater than 0.");

        }
    }
}
