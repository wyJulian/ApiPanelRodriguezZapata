using Domain.Incidents;
using FluentValidation;
using MediatR;

namespace Application.Incidents.Update
{
    public class UpdateIncidentHandler : IRequestHandler<UpdateIncidentCommand, IncidentDTO?>
    {
        private readonly IIncidentRepository _repository;
        private readonly IValidator<UpdateIncidentCommand> _validator;

        public UpdateIncidentHandler(IIncidentRepository repository, IValidator<UpdateIncidentCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<IncidentDTO?> Handle(UpdateIncidentCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetIncidentByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.TruckId = request.TruckId;
            entity.Date = request.Date;
            entity.Text = request.Text;
            entity.ReportedBy = request.ReportedBy;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateIncidentAsync(entity);
            return new IncidentDTO
            {
                Id = updated.Id,
                TruckId = updated.TruckId,
                Date = updated.Date,
                Text = updated.Text,
                ReportedBy = updated.ReportedBy,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
