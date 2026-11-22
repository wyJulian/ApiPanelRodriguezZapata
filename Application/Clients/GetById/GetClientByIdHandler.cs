using Domain.Clients;
using FluentValidation;
using MediatR;

namespace Application.Clients.GetById
{
    public class GetClientByIdHandler : IRequestHandler<GetClientByIdQuery, ClientDTO?>
    {
        private readonly IClientRepository _repository;
        private readonly IValidator<GetClientByIdQuery> _validator;

        public GetClientByIdHandler(IClientRepository repository, IValidator<GetClientByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<ClientDTO?> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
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

            return new ClientDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                TaxId = entity.TaxId,
                Phone = entity.Phone,
                Email = entity.Email,
                ReportByMaterial = entity.ReportByMaterial,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
