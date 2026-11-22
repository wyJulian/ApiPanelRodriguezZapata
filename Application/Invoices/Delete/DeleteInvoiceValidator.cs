using FluentValidation;
using Domain.Invoices;

namespace Application.Invoices.Delete
{
    public class DeleteInvoiceValidator : AbstractValidator<DeleteInvoiceCommand>
    {


        public DeleteInvoiceValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
