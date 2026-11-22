using Domain.Clients;
using FluentValidation;
using MediatR;

namespace Application.Clients.Create
{
    public class CreateClientHandler : IRequestHandler<CreateClientCommand, ClientDTO>
    {
        private readonly IClientRepository _repository;
        private readonly IValidator<CreateClientCommand> _validator;

        public CreateClientHandler(IClientRepository repository, IValidator<CreateClientCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<ClientDTO> Handle(CreateClientCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Client
            {
                Name = request.Name,
                TaxId = request.TaxId,
                Phone = request.Phone,
                Email = request.Email,
                ReportByMaterial = request.ReportByMaterial,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddClientAsync(entity);
            return new ClientDTO
            {
                Id = created.Id,
                Name = created.Name,
                TaxId = created.TaxId,
                Phone = created.Phone,
                Email = created.Email,
                ReportByMaterial = created.ReportByMaterial,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
