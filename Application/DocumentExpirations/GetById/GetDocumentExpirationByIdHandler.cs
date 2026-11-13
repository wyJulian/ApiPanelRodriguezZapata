using Domain.DocumentExpirations;
using FluentValidation;
using MediatR;

namespace Application.DocumentExpirations.GetById
{
    public class GetDocumentExpirationByIdHandler : IRequestHandler<GetDocumentExpirationByIdQuery, DocumentExpirationDTO?>
    {
        private readonly IDocumentExpirationRepository _repository;
        private readonly IValidator<GetDocumentExpirationByIdQuery> _validator;

        public GetDocumentExpirationByIdHandler(IDocumentExpirationRepository repository, IValidator<GetDocumentExpirationByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<DocumentExpirationDTO?> Handle(GetDocumentExpirationByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetDocumentExpirationByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            return new DocumentExpirationDTO
            {
                Id = entity.Id,
                TruckId = entity.TruckId,
                Document = entity.Document,
                ExpirationDate = entity.ExpirationDate,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
