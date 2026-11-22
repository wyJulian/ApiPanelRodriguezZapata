using FluentValidation;

namespace Application.Invoices.RemovePdf
{
    public class RemoveInvoicePdfValidator : AbstractValidator<RemoveInvoicePdfCommand>
    {
        public RemoveInvoicePdfValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
