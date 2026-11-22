using Domain.Clients;
using FluentValidation;
using MediatR;

namespace Application.Clients.Update
{
    public class UpdateClientHandler : IRequestHandler<UpdateClientCommand, ClientDTO?>
    {
        private readonly IClientRepository _repository;
        private readonly IValidator<UpdateClientCommand> _validator;

        public UpdateClientHandler(IClientRepository repository, IValidator<UpdateClientCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<ClientDTO?> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetClientByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.Name = request.Name;
            entity.TaxId = request.TaxId;
            entity.Phone = request.Phone;
            entity.Email = request.Email;
            entity.ReportByMaterial = request.ReportByMaterial;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateClientAsync(entity);
            return new ClientDTO
            {
                Id = updated.Id,
                Name = updated.Name,
                TaxId = updated.TaxId,
                Phone = updated.Phone,
                Email = updated.Email,
                ReportByMaterial = updated.ReportByMaterial,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
