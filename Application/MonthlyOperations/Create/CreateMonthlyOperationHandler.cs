using Domain.MonthlyOperations;
using FluentValidation;
using MediatR;

namespace Application.MonthlyOperations.Create
{
    public class CreateMonthlyOperationHandler : IRequestHandler<CreateMonthlyOperationCommand, MonthlyOperationDTO>
    {
        private readonly IMonthlyOperationRepository _repository;
        private readonly IValidator<CreateMonthlyOperationCommand> _validator;

        public CreateMonthlyOperationHandler(IMonthlyOperationRepository repository, IValidator<CreateMonthlyOperationCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<MonthlyOperationDTO> Handle(CreateMonthlyOperationCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new MonthlyOperation
            {
                TruckId = request.TruckId,
                Month = request.Month,
                StartKm = request.StartKm,
                EndKm = request.EndKm,
                Gallons = request.Gallons,
                Days = request.Days,
                Hours = request.Hours,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddMonthlyOperationAsync(entity);
            return new MonthlyOperationDTO
            {
                Id = created.Id,
                TruckId = created.TruckId,
                Month = created.Month,
                StartKm = created.StartKm,
                EndKm = created.EndKm,
                Gallons = created.Gallons,
                Days = created.Days,
                Hours = created.Hours,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
