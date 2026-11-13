using Domain.RolePermissions;
using Domain.Roles;
using Domain.UserRoles;
using FluentValidation;
using MediatR;

namespace Application.Roles.Update
{
    public class UpdateRoleHandler : IRequestHandler<UpdateRoleCommand, RoleDTO?>
    {
        private readonly IRoleRepository _repository;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IValidator<UpdateRoleCommand> _validator;

        public UpdateRoleHandler(IRoleRepository repository, IRolePermissionRepository rolePermissionRepository, IUserRoleRepository userRoleRepository, IValidator<UpdateRoleCommand> validator)
        {
            _repository = repository;
            _rolePermissionRepository = rolePermissionRepository;
            _userRoleRepository = userRoleRepository;
            _validator = validator;
        }

        public async Task<RoleDTO?> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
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

            entity.Name = request.Name.Trim();
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateRoleAsync(entity);
            return new RoleDTO
            {
                Id = updated.Id,
                Name = updated.Name,
                IsSystem = updated.IsSystem,
                PageIds = (await _rolePermissionRepository.GetAllRolePermissionsAsync(roleId: updated.Id)).Select(x => x.PageId).ToList(),
                UserCount = await _userRoleRepository.CountByRoleIdAsync(updated.Id),
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
