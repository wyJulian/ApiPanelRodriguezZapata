using FluentValidation;

namespace Application.Invoices.GetPdf
{
    public class GetInvoicePdfValidator : AbstractValidator<GetInvoicePdfQuery>
    {
        public GetInvoicePdfValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
