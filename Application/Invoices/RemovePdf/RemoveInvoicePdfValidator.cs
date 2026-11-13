using FluentValidation;

namespace Application.Invoices.RemovePdf
{
    public class RemoveInvoicePdfValidator : AbstractValidator<RemoveInvoicePdfCommand>
    {
        public RemoveInvoicePdfValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Invoice ID must be greater than 0.");
        }
    }
}
