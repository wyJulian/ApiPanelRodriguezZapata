using FluentValidation;

namespace Application.BillingStatements.Export
{
    public class ExportBillingStatementValidator : AbstractValidator<ExportBillingStatementQuery>
    {
        public ExportBillingStatementValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatement ID must be greater than 0.");
        }
    }
}
