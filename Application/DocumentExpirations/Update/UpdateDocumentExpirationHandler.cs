using Domain.DocumentExpirations;
using FluentValidation;
using MediatR;

namespace Application.DocumentExpirations.Update
{
    public class UpdateDocumentExpirationHandler : IRequestHandler<UpdateDocumentExpirationCommand, DocumentExpirationDTO?>
    {
        private readonly IDocumentExpirationRepository _repository;
        private readonly IValidator<UpdateDocumentExpirationCommand> _validator;

        public UpdateDocumentExpirationHandler(IDocumentExpirationRepository repository, IValidator<UpdateDocumentExpirationCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<DocumentExpirationDTO?> Handle(UpdateDocumentExpirationCommand request, CancellationToken cancellationToken)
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

            entity.TruckId = request.TruckId;
            entity.Document = request.Document;
            entity.ExpirationDate = request.ExpirationDate;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateDocumentExpirationAsync(entity);
            return new DocumentExpirationDTO
            {
                Id = updated.Id,
                TruckId = updated.TruckId,
                Document = updated.Document,
                ExpirationDate = updated.ExpirationDate,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
