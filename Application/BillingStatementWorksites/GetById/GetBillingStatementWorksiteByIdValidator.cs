using FluentValidation;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.GetById
{
    public class GetBillingStatementWorksiteByIdValidator : AbstractValidator<GetBillingStatementWorksiteByIdQuery>
    {
        public GetBillingStatementWorksiteByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
