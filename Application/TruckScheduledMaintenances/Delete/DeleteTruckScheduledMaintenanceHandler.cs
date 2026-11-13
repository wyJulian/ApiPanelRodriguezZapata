using Domain.Trucks;
using FluentValidation;
using MediatR;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.Delete
{
    public class DeleteTruckScheduledMaintenanceHandler : IRequestHandler<DeleteTruckScheduledMaintenanceCommand, bool>
    {
        private readonly ITruckScheduledMaintenanceRepository _repository;
        private readonly IValidator<DeleteTruckScheduledMaintenanceCommand> _validator;


        public DeleteTruckScheduledMaintenanceHandler(ITruckScheduledMaintenanceRepository repository, IValidator<DeleteTruckScheduledMaintenanceCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteTruckScheduledMaintenanceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetTruckScheduledMaintenanceByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteTruckScheduledMaintenanceAsync(request.Id);
        }
    }
}
