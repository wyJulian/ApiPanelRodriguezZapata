using Domain.RolePermissions;
using Domain.Roles;
using Domain.UserRoles;
using FluentValidation;
using MediatR;

namespace Application.Roles.GetById
{
    public class GetRoleByIdHandler : IRequestHandler<GetRoleByIdQuery, RoleDTO?>
    {
        private readonly IRoleRepository _repository;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IValidator<GetRoleByIdQuery> _validator;

        public GetRoleByIdHandler(IRoleRepository repository, IRolePermissionRepository rolePermissionRepository, IUserRoleRepository userRoleRepository, IValidator<GetRoleByIdQuery> validator)
        {
            _repository = repository;
            _rolePermissionRepository = rolePermissionRepository;
            _userRoleRepository = userRoleRepository;
            _validator = validator;
        }

        public async Task<RoleDTO?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetRoleByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            return new RoleDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                IsSystem = entity.IsSystem,
                PageIds = (await _rolePermissionRepository.GetAllRolePermissionsAsync(roleId: entity.Id)).Select(x => x.PageId).ToList(),
                UserCount = await _userRoleRepository.CountByRoleIdAsync(entity.Id),
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
