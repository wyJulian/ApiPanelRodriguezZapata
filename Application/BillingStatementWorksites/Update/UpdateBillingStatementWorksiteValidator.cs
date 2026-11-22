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

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.BillingStatementId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _billingStatementRepository.GetBillingStatementByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró la relación (código {x.BillingStatementId}).");

            RuleFor(x => x.WorksiteId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró la obra (código {x.WorksiteId}).");
        }
    }
}
