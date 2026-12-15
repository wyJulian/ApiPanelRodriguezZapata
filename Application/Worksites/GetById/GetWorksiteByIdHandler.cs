using Domain.Worksites;
using FluentValidation;
using MediatR;

namespace Application.Worksites.GetById
{
    public class GetWorksiteByIdHandler : IRequestHandler<GetWorksiteByIdQuery, WorksiteDTO?>
    {
        private readonly IWorksiteRepository _repository;
        private readonly IValidator<GetWorksiteByIdQuery> _validator;

        public GetWorksiteByIdHandler(IWorksiteRepository repository, IValidator<GetWorksiteByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<WorksiteDTO?> Handle(GetWorksiteByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetWorksiteByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            return new WorksiteDTO
            {
                Id = entity.Id,
                ClientId = entity.ClientId,
                Name = entity.Name,
                Location = entity.Location,
                Contact = entity.Contact,
                Phone = entity.Phone,
                Email = entity.Email,
                Status = entity.Status,
                ChargeType = entity.ChargeType,
                KmTariff = entity.KmTariff,
                DefaultKm = entity.DefaultKm,
                TripPrice = entity.TripPrice,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
