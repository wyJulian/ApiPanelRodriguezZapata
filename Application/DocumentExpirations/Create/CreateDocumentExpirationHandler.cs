using Domain.DocumentExpirations;
using FluentValidation;
using MediatR;

namespace Application.DocumentExpirations.Create
{
    public class CreateDocumentExpirationHandler : IRequestHandler<CreateDocumentExpirationCommand, DocumentExpirationDTO>
    {
        private readonly IDocumentExpirationRepository _repository;
        private readonly IValidator<CreateDocumentExpirationCommand> _validator;

        public CreateDocumentExpirationHandler(IDocumentExpirationRepository repository, IValidator<CreateDocumentExpirationCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<DocumentExpirationDTO> Handle(CreateDocumentExpirationCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new DocumentExpiration
            {
                TruckId = request.TruckId,
                Document = request.Document,
                ExpirationDate = request.ExpirationDate,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddDocumentExpirationAsync(entity);
            return new DocumentExpirationDTO
            {
                Id = created.Id,
                TruckId = created.TruckId,
                Document = created.Document,
                ExpirationDate = created.ExpirationDate,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
