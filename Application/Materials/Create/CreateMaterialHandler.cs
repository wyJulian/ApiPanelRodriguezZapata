using Domain.Materials;
using FluentValidation;
using MediatR;

namespace Application.Materials.Create
{
    public class CreateMaterialHandler : IRequestHandler<CreateMaterialCommand, MaterialDTO>
    {
        private readonly IMaterialRepository _repository;
        private readonly IValidator<CreateMaterialCommand> _validator;

        public CreateMaterialHandler(IMaterialRepository repository, IValidator<CreateMaterialCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<MaterialDTO> Handle(CreateMaterialCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Material
            {
                WorksiteId = request.WorksiteId,
                Name = request.Name.Trim(),
                DensityTonsPerM3 = request.DensityTonsPerM3,
                PricePerM3 = request.PricePerM3,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddMaterialAsync(entity);
            return new MaterialDTO
            {
                Id = created.Id,
                WorksiteId = created.WorksiteId,
                Name = created.Name,
                DensityTonsPerM3 = created.DensityTonsPerM3,
                PricePerM3 = created.PricePerM3,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
