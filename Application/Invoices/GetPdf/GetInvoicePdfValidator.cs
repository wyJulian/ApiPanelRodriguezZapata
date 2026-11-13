using FluentValidation;

namespace Application.Invoices.GetPdf
{
    public class GetInvoicePdfValidator : AbstractValidator<GetInvoicePdfQuery>
    {
        public GetInvoicePdfValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Invoice ID must be greater than 0.");
        }
    }
}
