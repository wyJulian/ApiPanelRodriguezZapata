using Domain.DocumentExpirations;
using FluentValidation;
using MediatR;

namespace Application.DocumentExpirations.Delete
{
    public class DeleteDocumentExpirationHandler : IRequestHandler<DeleteDocumentExpirationCommand, bool>
    {
        private readonly IDocumentExpirationRepository _repository;
        private readonly IValidator<DeleteDocumentExpirationCommand> _validator;


        public DeleteDocumentExpirationHandler(IDocumentExpirationRepository repository, IValidator<DeleteDocumentExpirationCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteDocumentExpirationCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetDocumentExpirationByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteDocumentExpirationAsync(request.Id);
        }
    }
}
