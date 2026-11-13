using Domain.Trucks;
using FluentValidation;
using MediatR;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.GetById
{
    public class GetTruckScheduledMaintenanceByIdHandler : IRequestHandler<GetTruckScheduledMaintenanceByIdQuery, TruckScheduledMaintenanceDTO?>
    {
        private readonly ITruckScheduledMaintenanceRepository _repository;
        private readonly IValidator<GetTruckScheduledMaintenanceByIdQuery> _validator;

        public GetTruckScheduledMaintenanceByIdHandler(ITruckScheduledMaintenanceRepository repository, IValidator<GetTruckScheduledMaintenanceByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TruckScheduledMaintenanceDTO?> Handle(GetTruckScheduledMaintenanceByIdQuery request, CancellationToken cancellationToken)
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

            return new TruckScheduledMaintenanceDTO
            {
                Id = entity.Id,
                TruckId = entity.TruckId,
                Activity = entity.Activity,
                IntervalKm = entity.IntervalKm,
                LastKm = entity.LastKm,
                NextKm = entity.NextKm,
                Date = entity.Date,
                Notes = entity.Notes,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
