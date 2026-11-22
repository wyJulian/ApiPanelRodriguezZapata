using FluentValidation;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Delete
{
    public class DeleteInvoicePaymentValidator : AbstractValidator<DeleteInvoicePaymentCommand>
    {


        public DeleteInvoicePaymentValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
