using Domain.Trucks;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.TruckScheduledMaintenances;
using Domain.TruckTires;

namespace Application.Trucks.Delete
{
    public class DeleteTruckHandler : IRequestHandler<DeleteTruckCommand, bool>
    {
        private readonly ITruckRepository _repository;
        private readonly IValidator<DeleteTruckCommand> _validator;
        private readonly ITruckScheduledMaintenanceRepository _truckScheduledMaintenanceRepository;
        private readonly ITruckTireRepository _truckTireRepository;

        public DeleteTruckHandler(ITruckRepository repository, IValidator<DeleteTruckCommand> validator, ITruckScheduledMaintenanceRepository truckScheduledMaintenanceRepository, ITruckTireRepository truckTireRepository)
        {
            _repository = repository;
            _validator = validator;
            _truckScheduledMaintenanceRepository = truckScheduledMaintenanceRepository;
            _truckTireRepository = truckTireRepository;
        }

        public async Task<bool> Handle(DeleteTruckCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetTruckByIdAsync(request.Id) == null)
            {
                return false;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _truckScheduledMaintenanceRepository.DeleteByTruckIdAsync(request.Id);
            await _truckTireRepository.DeleteByTruckIdAsync(request.Id);
            var deleted = await _repository.DeleteTruckAsync(request.Id);
            scope.Complete();
            return deleted;
        }
    }
}
