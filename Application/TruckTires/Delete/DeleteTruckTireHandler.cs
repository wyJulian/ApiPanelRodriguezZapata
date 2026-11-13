using Domain.Trucks;
using FluentValidation;
using MediatR;
using Domain.TruckTires;

namespace Application.TruckTires.Delete
{
    public class DeleteTruckTireHandler : IRequestHandler<DeleteTruckTireCommand, bool>
    {
        private readonly ITruckTireRepository _repository;
        private readonly IValidator<DeleteTruckTireCommand> _validator;


        public DeleteTruckTireHandler(ITruckTireRepository repository, IValidator<DeleteTruckTireCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteTruckTireCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetTruckTireByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteTruckTireAsync(request.Id);
        }
    }
}
