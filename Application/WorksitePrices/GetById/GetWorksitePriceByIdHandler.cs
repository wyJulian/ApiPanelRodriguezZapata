using Domain.Worksites;
using FluentValidation;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.GetById
{
    public class GetWorksitePriceByIdHandler : IRequestHandler<GetWorksitePriceByIdQuery, WorksitePriceDTO?>
    {
        private readonly IWorksitePriceRepository _repository;
        private readonly IValidator<GetWorksitePriceByIdQuery> _validator;

        public GetWorksitePriceByIdHandler(IWorksitePriceRepository repository, IValidator<GetWorksitePriceByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<WorksitePriceDTO?> Handle(GetWorksitePriceByIdQuery request, CancellationToken cancellationToken)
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

            return new WorksitePriceDTO
            {
                Id = entity.Id,
                WorksiteId = entity.WorksiteId,
                Material = entity.Material,
                PricePerM3 = entity.PricePerM3,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
