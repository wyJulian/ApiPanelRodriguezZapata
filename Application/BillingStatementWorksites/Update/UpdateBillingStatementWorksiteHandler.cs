using Domain.BillingStatements;
using FluentValidation;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.Update
{
    public class UpdateBillingStatementWorksiteHandler : IRequestHandler<UpdateBillingStatementWorksiteCommand, BillingStatementWorksiteDTO?>
    {
        private readonly IBillingStatementWorksiteRepository _repository;
        private readonly IValidator<UpdateBillingStatementWorksiteCommand> _validator;

        public UpdateBillingStatementWorksiteHandler(IBillingStatementWorksiteRepository repository, IValidator<UpdateBillingStatementWorksiteCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<BillingStatementWorksiteDTO?> Handle(UpdateBillingStatementWorksiteCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetBillingStatementWorksiteByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.BillingStatementId = request.BillingStatementId;
            entity.WorksiteId = request.WorksiteId;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateBillingStatementWorksiteAsync(entity);
            return new BillingStatementWorksiteDTO
            {
                Id = updated.Id,
                BillingStatementId = updated.BillingStatementId,
                WorksiteId = updated.WorksiteId,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
