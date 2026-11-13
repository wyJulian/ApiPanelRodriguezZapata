using Domain.Worksites;
using FluentValidation;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.Create
{
    public class CreateWorksitePriceHandler : IRequestHandler<CreateWorksitePriceCommand, WorksitePriceDTO>
    {
        private readonly IWorksitePriceRepository _repository;
        private readonly IValidator<CreateWorksitePriceCommand> _validator;

        public CreateWorksitePriceHandler(IWorksitePriceRepository repository, IValidator<CreateWorksitePriceCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<WorksitePriceDTO> Handle(CreateWorksitePriceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new WorksitePrice
            {
                WorksiteId = request.WorksiteId,
                Material = request.Material,
                PricePerM3 = request.PricePerM3,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddWorksitePriceAsync(entity);
            return new WorksitePriceDTO
            {
                Id = created.Id,
                WorksiteId = created.WorksiteId,
                Material = created.Material,
                PricePerM3 = created.PricePerM3,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
