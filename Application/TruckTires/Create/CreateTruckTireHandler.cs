using Domain.Trucks;
using FluentValidation;
using MediatR;
using Domain.TruckTires;

namespace Application.TruckTires.Create
{
    public class CreateTruckTireHandler : IRequestHandler<CreateTruckTireCommand, TruckTireDTO>
    {
        private readonly ITruckTireRepository _repository;
        private readonly IValidator<CreateTruckTireCommand> _validator;

        public CreateTruckTireHandler(ITruckTireRepository repository, IValidator<CreateTruckTireCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TruckTireDTO> Handle(CreateTruckTireCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new TruckTire
            {
                TruckId = request.TruckId,
                Position = request.Position,
                Brand = request.Brand,
                TreadDepthMm = request.TreadDepthMm,
                PressurePsi = request.PressurePsi,
                Condition = request.Condition,
                Notes = request.Notes,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddTruckTireAsync(entity);
            return new TruckTireDTO
            {
                Id = created.Id,
                TruckId = created.TruckId,
                Position = created.Position,
                Brand = created.Brand,
                TreadDepthMm = created.TreadDepthMm,
                PressurePsi = created.PressurePsi,
                Condition = created.Condition,
                Notes = created.Notes,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
