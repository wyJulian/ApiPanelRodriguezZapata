using Domain.Worksites;
using FluentValidation;
using MediatR;

namespace Application.Worksites.Update
{
    public class UpdateWorksiteHandler : IRequestHandler<UpdateWorksiteCommand, WorksiteDTO?>
    {
        private readonly IWorksiteRepository _repository;
        private readonly IValidator<UpdateWorksiteCommand> _validator;

        public UpdateWorksiteHandler(IWorksiteRepository repository, IValidator<UpdateWorksiteCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<WorksiteDTO?> Handle(UpdateWorksiteCommand request, CancellationToken cancellationToken)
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

            entity.ClientId = request.ClientId;
            entity.Name = request.Name;
            entity.Location = request.Location;
            entity.Contact = request.Contact;
            entity.Phone = request.Phone;
            entity.Email = request.Email;
            entity.Status = request.Status;
            entity.ChargeType = request.ChargeType;
            entity.KmTariff = request.ChargeType == "km" ? request.KmTariff : null;
            entity.DefaultKm = request.ChargeType == "km" ? request.DefaultKm : null;
            entity.TripPrice = request.ChargeType == "trip" ? request.TripPrice : null;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateWorksiteAsync(entity);
            return new WorksiteDTO
            {
                Id = updated.Id,
                ClientId = updated.ClientId,
                Name = updated.Name,
                Location = updated.Location,
                Contact = updated.Contact,
                Phone = updated.Phone,
                Email = updated.Email,
                Status = updated.Status,
                ChargeType = updated.ChargeType,
                KmTariff = updated.KmTariff,
                DefaultKm = updated.DefaultKm,
                TripPrice = updated.TripPrice,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
