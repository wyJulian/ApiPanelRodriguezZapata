using Domain.Worksites;
using FluentValidation;
using MediatR;

namespace Application.Worksites.Create
{
    public class CreateWorksiteHandler : IRequestHandler<CreateWorksiteCommand, WorksiteDTO>
    {
        private readonly IWorksiteRepository _repository;
        private readonly IValidator<CreateWorksiteCommand> _validator;

        public CreateWorksiteHandler(IWorksiteRepository repository, IValidator<CreateWorksiteCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<WorksiteDTO> Handle(CreateWorksiteCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Worksite
            {
                ClientId = request.ClientId,
                Name = request.Name,
                Location = request.Location,
                Contact = request.Contact,
                Phone = request.Phone,
                Email = request.Email,
                Status = request.Status,
                ChargeType = request.ChargeType,
                KmTariff = request.ChargeType == "km" ? request.KmTariff : null,
                DefaultKm = request.ChargeType == "km" ? request.DefaultKm : null,
                TripPrice = request.ChargeType == "trip" ? request.TripPrice : null,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddWorksiteAsync(entity);
            return new WorksiteDTO
            {
                Id = created.Id,
                ClientId = created.ClientId,
                Name = created.Name,
                Location = created.Location,
                Contact = created.Contact,
                Phone = created.Phone,
                Email = created.Email,
                Status = created.Status,
                ChargeType = created.ChargeType,
                KmTariff = created.KmTariff,
                DefaultKm = created.DefaultKm,
                TripPrice = created.TripPrice,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
