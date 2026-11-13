using FluentValidation;
using Domain.BillingStatements;

namespace Application.BillingStatements.GetById
{
    public class GetBillingStatementByIdValidator : AbstractValidator<GetBillingStatementByIdQuery>
    {
        public GetBillingStatementByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatement ID must be greater than 0.");
        }
    }
}
