using FluentValidation;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.GetById
{
    public class GetInvoicePaymentByIdValidator : AbstractValidator<GetInvoicePaymentByIdQuery>
    {
        public GetInvoicePaymentByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
