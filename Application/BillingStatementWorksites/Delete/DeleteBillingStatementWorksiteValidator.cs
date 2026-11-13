using FluentValidation;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.Delete
{
    public class DeleteBillingStatementWorksiteValidator : AbstractValidator<DeleteBillingStatementWorksiteCommand>
    {


        public DeleteBillingStatementWorksiteValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatementWorksite ID must be greater than 0.");

        }
    }
}
