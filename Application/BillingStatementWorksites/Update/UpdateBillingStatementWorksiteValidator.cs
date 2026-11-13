using Domain.BillingStatements;
using Domain.Worksites;
using FluentValidation;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.Update
{
    public class UpdateBillingStatementWorksiteValidator : AbstractValidator<UpdateBillingStatementWorksiteCommand>
    {
        private readonly IBillingStatementRepository _billingStatementRepository;
        private readonly IWorksiteRepository _worksiteRepository;

        public UpdateBillingStatementWorksiteValidator(IBillingStatementRepository billingStatementRepository, IWorksiteRepository worksiteRepository)
        {
            _billingStatementRepository = billingStatementRepository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatementWorksite ID must be greater than 0.");

            RuleFor(x => x.BillingStatementId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _billingStatementRepository.GetBillingStatementByIdAsync(id) != null)
                .WithMessage(x => $"The BillingStatement record {x.BillingStatementId} does not exist.");

            RuleFor(x => x.WorksiteId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id) != null)
                .WithMessage(x => $"The Worksite record {x.WorksiteId} does not exist.");
        }
    }
}
