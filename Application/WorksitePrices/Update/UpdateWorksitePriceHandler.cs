using Domain.Worksites;
using FluentValidation;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.Update
{
    public class UpdateWorksitePriceHandler : IRequestHandler<UpdateWorksitePriceCommand, WorksitePriceDTO?>
    {
        private readonly IWorksitePriceRepository _repository;
        private readonly IValidator<UpdateWorksitePriceCommand> _validator;

        public UpdateWorksitePriceHandler(IWorksitePriceRepository repository, IValidator<UpdateWorksitePriceCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<WorksitePriceDTO?> Handle(UpdateWorksitePriceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetWorksitePriceByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.WorksiteId = request.WorksiteId;
            entity.Material = request.Material;
            entity.PricePerM3 = request.PricePerM3;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateWorksitePriceAsync(entity);
            return new WorksitePriceDTO
            {
                Id = updated.Id,
                WorksiteId = updated.WorksiteId,
                Material = updated.Material,
                PricePerM3 = updated.PricePerM3,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
