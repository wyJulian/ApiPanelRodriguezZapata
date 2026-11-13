using Domain.MonthlyOperations;
using FluentValidation;
using MediatR;

namespace Application.MonthlyOperations.GetById
{
    public class GetMonthlyOperationByIdHandler : IRequestHandler<GetMonthlyOperationByIdQuery, MonthlyOperationDTO?>
    {
        private readonly IMonthlyOperationRepository _repository;
        private readonly IValidator<GetMonthlyOperationByIdQuery> _validator;

        public GetMonthlyOperationByIdHandler(IMonthlyOperationRepository repository, IValidator<GetMonthlyOperationByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<MonthlyOperationDTO?> Handle(GetMonthlyOperationByIdQuery request, CancellationToken cancellationToken)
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

            return new MonthlyOperationDTO
            {
                Id = entity.Id,
                TruckId = entity.TruckId,
                Month = entity.Month,
                StartKm = entity.StartKm,
                EndKm = entity.EndKm,
                Gallons = entity.Gallons,
                Days = entity.Days,
                Hours = entity.Hours,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
