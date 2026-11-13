using Domain.Trips;
using FluentValidation;
using MediatR;

namespace Application.Trips.Delete
{
    public class DeleteTripHandler : IRequestHandler<DeleteTripCommand, bool>
    {
        private readonly ITripRepository _repository;
        private readonly IValidator<DeleteTripCommand> _validator;


        public DeleteTripHandler(ITripRepository repository, IValidator<DeleteTripCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteTripCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetTripByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteTripAsync(request.Id);
        }
    }
}
