using Domain.BillingStatements;
using FluentValidation;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.Create
{
    public class CreateBillingStatementWorksiteHandler : IRequestHandler<CreateBillingStatementWorksiteCommand, BillingStatementWorksiteDTO>
    {
        private readonly IBillingStatementWorksiteRepository _repository;
        private readonly IValidator<CreateBillingStatementWorksiteCommand> _validator;

        public CreateBillingStatementWorksiteHandler(IBillingStatementWorksiteRepository repository, IValidator<CreateBillingStatementWorksiteCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<BillingStatementWorksiteDTO> Handle(CreateBillingStatementWorksiteCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new BillingStatementWorksite
            {
                BillingStatementId = request.BillingStatementId,
                WorksiteId = request.WorksiteId,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddBillingStatementWorksiteAsync(entity);
            return new BillingStatementWorksiteDTO
            {
                Id = created.Id,
                BillingStatementId = created.BillingStatementId,
                WorksiteId = created.WorksiteId,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
