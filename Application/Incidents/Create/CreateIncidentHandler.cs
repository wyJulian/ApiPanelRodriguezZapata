using Domain.Incidents;
using FluentValidation;
using MediatR;

namespace Application.Incidents.Create
{
    public class CreateIncidentHandler : IRequestHandler<CreateIncidentCommand, IncidentDTO>
    {
        private readonly IIncidentRepository _repository;
        private readonly IValidator<CreateIncidentCommand> _validator;

        public CreateIncidentHandler(IIncidentRepository repository, IValidator<CreateIncidentCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<IncidentDTO> Handle(CreateIncidentCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Incident
            {
                TruckId = request.TruckId,
                Date = request.Date,
                Text = request.Text,
                ReportedBy = request.ReportedBy,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddIncidentAsync(entity);
            return new IncidentDTO
            {
                Id = created.Id,
                TruckId = created.TruckId,
                Date = created.Date,
                Text = created.Text,
                ReportedBy = created.ReportedBy,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
