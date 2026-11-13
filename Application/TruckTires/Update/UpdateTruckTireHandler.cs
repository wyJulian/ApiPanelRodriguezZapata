using Domain.Trucks;
using FluentValidation;
using MediatR;
using Domain.TruckTires;

namespace Application.TruckTires.Update
{
    public class UpdateTruckTireHandler : IRequestHandler<UpdateTruckTireCommand, TruckTireDTO?>
    {
        private readonly ITruckTireRepository _repository;
        private readonly IValidator<UpdateTruckTireCommand> _validator;

        public UpdateTruckTireHandler(ITruckTireRepository repository, IValidator<UpdateTruckTireCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TruckTireDTO?> Handle(UpdateTruckTireCommand request, CancellationToken cancellationToken)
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

            entity.TruckId = request.TruckId;
            entity.Position = request.Position;
            entity.Brand = request.Brand;
            entity.TreadDepthMm = request.TreadDepthMm;
            entity.PressurePsi = request.PressurePsi;
            entity.Condition = request.Condition;
            entity.Notes = request.Notes;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateTruckTireAsync(entity);
            return new TruckTireDTO
            {
                Id = updated.Id,
                TruckId = updated.TruckId,
                Position = updated.Position,
                Brand = updated.Brand,
                TreadDepthMm = updated.TreadDepthMm,
                PressurePsi = updated.PressurePsi,
                Condition = updated.Condition,
                Notes = updated.Notes,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
