using Domain.MonthlyOperations;
using FluentValidation;
using MediatR;

namespace Application.MonthlyOperations.Update
{
    public class UpdateMonthlyOperationHandler : IRequestHandler<UpdateMonthlyOperationCommand, MonthlyOperationDTO?>
    {
        private readonly IMonthlyOperationRepository _repository;
        private readonly IValidator<UpdateMonthlyOperationCommand> _validator;

        public UpdateMonthlyOperationHandler(IMonthlyOperationRepository repository, IValidator<UpdateMonthlyOperationCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<MonthlyOperationDTO?> Handle(UpdateMonthlyOperationCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetMonthlyOperationByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.TruckId = request.TruckId;
            entity.Month = request.Month;
            entity.StartKm = request.StartKm;
            entity.EndKm = request.EndKm;
            entity.Gallons = request.Gallons;
            entity.Days = request.Days;
            entity.Hours = request.Hours;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateMonthlyOperationAsync(entity);
            return new MonthlyOperationDTO
            {
                Id = updated.Id,
                TruckId = updated.TruckId,
                Month = updated.Month,
                StartKm = updated.StartKm,
                EndKm = updated.EndKm,
                Gallons = updated.Gallons,
                Days = updated.Days,
                Hours = updated.Hours,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
