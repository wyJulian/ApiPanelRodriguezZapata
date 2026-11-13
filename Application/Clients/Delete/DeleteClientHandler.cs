using Domain.Clients;
using FluentValidation;
using MediatR;

namespace Application.Clients.Delete
{
    public class DeleteClientHandler : IRequestHandler<DeleteClientCommand, bool>
    {
        private readonly IClientRepository _repository;
        private readonly IValidator<DeleteClientCommand> _validator;


        public DeleteClientHandler(IClientRepository repository, IValidator<DeleteClientCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetClientByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteClientAsync(request.Id);
        }
    }
}
