using Domain.Incidents;
using FluentValidation;
using MediatR;

namespace Application.Incidents.Delete
{
    public class DeleteIncidentHandler : IRequestHandler<DeleteIncidentCommand, bool>
    {
        private readonly IIncidentRepository _repository;
        private readonly IValidator<DeleteIncidentCommand> _validator;


        public DeleteIncidentHandler(IIncidentRepository repository, IValidator<DeleteIncidentCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteIncidentCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetIncidentByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteIncidentAsync(request.Id);
        }
    }
}
