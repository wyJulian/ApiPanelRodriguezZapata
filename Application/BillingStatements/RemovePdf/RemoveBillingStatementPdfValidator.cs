using FluentValidation;

namespace Application.BillingStatements.RemovePdf
{
    public class RemoveBillingStatementPdfValidator : AbstractValidator<RemoveBillingStatementPdfCommand>
    {
        public RemoveBillingStatementPdfValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatement ID must be greater than 0.");
        }
    }
}
