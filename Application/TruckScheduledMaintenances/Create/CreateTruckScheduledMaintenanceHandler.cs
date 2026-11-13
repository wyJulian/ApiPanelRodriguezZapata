using Domain.Trucks;
using FluentValidation;
using MediatR;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.Create
{
    public class CreateTruckScheduledMaintenanceHandler : IRequestHandler<CreateTruckScheduledMaintenanceCommand, TruckScheduledMaintenanceDTO>
    {
        private readonly ITruckScheduledMaintenanceRepository _repository;
        private readonly IValidator<CreateTruckScheduledMaintenanceCommand> _validator;

        public CreateTruckScheduledMaintenanceHandler(ITruckScheduledMaintenanceRepository repository, IValidator<CreateTruckScheduledMaintenanceCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TruckScheduledMaintenanceDTO> Handle(CreateTruckScheduledMaintenanceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new TruckScheduledMaintenance
            {
                TruckId = request.TruckId,
                Activity = request.Activity,
                IntervalKm = request.IntervalKm,
                LastKm = request.LastKm,
                NextKm = request.NextKm,
                Date = request.Date,
                Notes = request.Notes,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddTruckScheduledMaintenanceAsync(entity);
            return new TruckScheduledMaintenanceDTO
            {
                Id = created.Id,
                TruckId = created.TruckId,
                Activity = created.Activity,
                IntervalKm = created.IntervalKm,
                LastKm = created.LastKm,
                NextKm = created.NextKm,
                Date = created.Date,
                Notes = created.Notes,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
