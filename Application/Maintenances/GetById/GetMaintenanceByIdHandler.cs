using Domain.Maintenances;
using FluentValidation;
using MediatR;

namespace Application.Maintenances.GetById
{
    public class GetMaintenanceByIdHandler : IRequestHandler<GetMaintenanceByIdQuery, MaintenanceDTO?>
    {
        private readonly IMaintenanceRepository _repository;
        private readonly IValidator<GetMaintenanceByIdQuery> _validator;

        public GetMaintenanceByIdHandler(IMaintenanceRepository repository, IValidator<GetMaintenanceByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<MaintenanceDTO?> Handle(GetMaintenanceByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetMaintenanceByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            return new MaintenanceDTO
            {
                Id = entity.Id,
                TruckId = entity.TruckId,
                Date = entity.Date,
                Km = entity.Km,
                Type = entity.Type,
                System = entity.System,
                Description = entity.Description,
                Parts = entity.Parts,
                Workshop = entity.Workshop,
                Amount = entity.Amount,
                ScheduledActivity = entity.ScheduledActivity,
                ExpenseId = entity.ExpenseId,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
