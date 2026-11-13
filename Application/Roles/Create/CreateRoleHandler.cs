using Domain.Roles;
using FluentValidation;
using MediatR;

namespace Application.Roles.Create
{
    public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, RoleDTO>
    {
        private readonly IRoleRepository _repository;
        private readonly IValidator<CreateRoleCommand> _validator;

        public CreateRoleHandler(IRoleRepository repository, IValidator<CreateRoleCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<RoleDTO> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var created = await _repository.AddRoleAsync(new Role { Name = request.Name.Trim(), IsSystem = false, CreatedDate = DateTime.UtcNow });
            return new RoleDTO
            {
                Id = created.Id,
                Name = created.Name,
                IsSystem = created.IsSystem,
                PageIds = new List<int>(),
                UserCount = 0,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
