using Domain.Trucks;
using FluentValidation;
using MediatR;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.Update
{
    public class UpdateTruckScheduledMaintenanceHandler : IRequestHandler<UpdateTruckScheduledMaintenanceCommand, TruckScheduledMaintenanceDTO?>
    {
        private readonly ITruckScheduledMaintenanceRepository _repository;
        private readonly IValidator<UpdateTruckScheduledMaintenanceCommand> _validator;

        public UpdateTruckScheduledMaintenanceHandler(ITruckScheduledMaintenanceRepository repository, IValidator<UpdateTruckScheduledMaintenanceCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TruckScheduledMaintenanceDTO?> Handle(UpdateTruckScheduledMaintenanceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetTruckScheduledMaintenanceByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.TruckId = request.TruckId;
            entity.Activity = request.Activity;
            entity.IntervalKm = request.IntervalKm;
            entity.LastKm = request.LastKm;
            entity.NextKm = request.NextKm;
            entity.Date = request.Date;
            entity.Notes = request.Notes;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateTruckScheduledMaintenanceAsync(entity);
            return new TruckScheduledMaintenanceDTO
            {
                Id = updated.Id,
                TruckId = updated.TruckId,
                Activity = updated.Activity,
                IntervalKm = updated.IntervalKm,
                LastKm = updated.LastKm,
                NextKm = updated.NextKm,
                Date = updated.Date,
                Notes = updated.Notes,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
