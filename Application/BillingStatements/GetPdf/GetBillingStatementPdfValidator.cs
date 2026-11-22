using FluentValidation;

namespace Application.BillingStatements.GetPdf
{
    public class GetBillingStatementPdfValidator : AbstractValidator<GetBillingStatementPdfQuery>
    {
        public GetBillingStatementPdfValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
