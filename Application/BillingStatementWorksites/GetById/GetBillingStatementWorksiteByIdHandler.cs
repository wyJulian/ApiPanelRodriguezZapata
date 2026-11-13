using Domain.BillingStatements;
using FluentValidation;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.GetById
{
    public class GetBillingStatementWorksiteByIdHandler : IRequestHandler<GetBillingStatementWorksiteByIdQuery, BillingStatementWorksiteDTO?>
    {
        private readonly IBillingStatementWorksiteRepository _repository;
        private readonly IValidator<GetBillingStatementWorksiteByIdQuery> _validator;

        public GetBillingStatementWorksiteByIdHandler(IBillingStatementWorksiteRepository repository, IValidator<GetBillingStatementWorksiteByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<BillingStatementWorksiteDTO?> Handle(GetBillingStatementWorksiteByIdQuery request, CancellationToken cancellationToken)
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

            return new BillingStatementWorksiteDTO
            {
                Id = entity.Id,
                BillingStatementId = entity.BillingStatementId,
                WorksiteId = entity.WorksiteId,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
