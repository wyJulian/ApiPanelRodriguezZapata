using Domain.Incidents;
using FluentValidation;
using MediatR;

namespace Application.Incidents.GetById
{
    public class GetIncidentByIdHandler : IRequestHandler<GetIncidentByIdQuery, IncidentDTO?>
    {
        private readonly IIncidentRepository _repository;
        private readonly IValidator<GetIncidentByIdQuery> _validator;

        public GetIncidentByIdHandler(IIncidentRepository repository, IValidator<GetIncidentByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<IncidentDTO?> Handle(GetIncidentByIdQuery request, CancellationToken cancellationToken)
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

            return new IncidentDTO
            {
                Id = entity.Id,
                TruckId = entity.TruckId,
                Date = entity.Date,
                Text = entity.Text,
                ReportedBy = entity.ReportedBy,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
