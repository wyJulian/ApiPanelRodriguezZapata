using Domain.Materials;
using FluentValidation;
using MediatR;

namespace Application.Materials.GetById
{
    public class GetMaterialByIdHandler : IRequestHandler<GetMaterialByIdQuery, MaterialDTO?>
    {
        private readonly IMaterialRepository _repository;
        private readonly IValidator<GetMaterialByIdQuery> _validator;

        public GetMaterialByIdHandler(IMaterialRepository repository, IValidator<GetMaterialByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<MaterialDTO?> Handle(GetMaterialByIdQuery request, CancellationToken cancellationToken)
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

            return new MaterialDTO
            {
                Id = entity.Id,
                WorksiteId = entity.WorksiteId,
                Name = entity.Name,
                DensityTonsPerM3 = entity.DensityTonsPerM3,
                PricePerM3 = entity.PricePerM3,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
