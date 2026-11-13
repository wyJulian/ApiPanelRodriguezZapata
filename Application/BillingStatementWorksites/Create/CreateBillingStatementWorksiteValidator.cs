using Domain.BillingStatements;
using Domain.Worksites;
using FluentValidation;

namespace Application.BillingStatementWorksites.Create
{
    public class CreateBillingStatementWorksiteValidator : AbstractValidator<CreateBillingStatementWorksiteCommand>
    {
        private readonly IBillingStatementRepository _billingStatementRepository;
        private readonly IWorksiteRepository _worksiteRepository;

        public CreateBillingStatementWorksiteValidator(IBillingStatementRepository billingStatementRepository, IWorksiteRepository worksiteRepository)
        {
            _billingStatementRepository = billingStatementRepository;
            _worksiteRepository = worksiteRepository;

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
