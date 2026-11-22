using Domain.Materials;
using FluentValidation;
using MediatR;

namespace Application.Materials.Update
{
    public class UpdateMaterialHandler : IRequestHandler<UpdateMaterialCommand, MaterialDTO?>
    {
        private readonly IMaterialRepository _repository;
        private readonly IValidator<UpdateMaterialCommand> _validator;

        public UpdateMaterialHandler(IMaterialRepository repository, IValidator<UpdateMaterialCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<MaterialDTO?> Handle(UpdateMaterialCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetMaterialByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.WorksiteId = request.WorksiteId;
            entity.Name = request.Name.Trim();
            entity.DensityTonsPerM3 = request.DensityTonsPerM3;
            entity.PricePerM3 = request.PricePerM3;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateMaterialAsync(entity);
            return new MaterialDTO
            {
                Id = updated.Id,
                WorksiteId = updated.WorksiteId,
                Name = updated.Name,
                DensityTonsPerM3 = updated.DensityTonsPerM3,
                PricePerM3 = updated.PricePerM3,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
