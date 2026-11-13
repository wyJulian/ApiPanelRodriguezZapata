using Domain.Trucks;
using FluentValidation;
using MediatR;
using Domain.TruckTires;

namespace Application.TruckTires.GetById
{
    public class GetTruckTireByIdHandler : IRequestHandler<GetTruckTireByIdQuery, TruckTireDTO?>
    {
        private readonly ITruckTireRepository _repository;
        private readonly IValidator<GetTruckTireByIdQuery> _validator;

        public GetTruckTireByIdHandler(ITruckTireRepository repository, IValidator<GetTruckTireByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TruckTireDTO?> Handle(GetTruckTireByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetTruckTireByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            return new TruckTireDTO
            {
                Id = entity.Id,
                TruckId = entity.TruckId,
                Position = entity.Position,
                Brand = entity.Brand,
                TreadDepthMm = entity.TreadDepthMm,
                PressurePsi = entity.PressurePsi,
                Condition = entity.Condition,
                Notes = entity.Notes,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
