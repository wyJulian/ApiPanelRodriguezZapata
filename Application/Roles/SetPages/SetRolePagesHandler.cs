using Domain.RolePermissions;
using Domain.Roles;
using Domain.UserRoles;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.Roles.SetPages
{
    public class SetRolePagesHandler : IRequestHandler<SetRolePagesCommand, RoleDTO?>
    {
        private readonly IRoleRepository _repository;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IValidator<SetRolePagesCommand> _validator;

        public SetRolePagesHandler(IRoleRepository repository, IRolePermissionRepository rolePermissionRepository, IUserRoleRepository userRoleRepository, IValidator<SetRolePagesCommand> validator)
        {
            _repository = repository;
            _rolePermissionRepository = rolePermissionRepository;
            _userRoleRepository = userRoleRepository;
            _validator = validator;
        }

        public async Task<RoleDTO?> Handle(SetRolePagesCommand request, CancellationToken cancellationToken)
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

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _rolePermissionRepository.DeleteByRoleIdAsync(entity.Id);
            foreach (var pageId in request.PageIds.Distinct())
            {
                await _rolePermissionRepository.AddRolePermissionAsync(new RolePermission { RoleId = entity.Id, PageId = pageId, CreatedDate = DateTime.UtcNow });
            }

            var pageIds = (await _rolePermissionRepository.GetAllRolePermissionsAsync(roleId: entity.Id)).Select(x => x.PageId).ToList();
            var userCount = await _userRoleRepository.CountByRoleIdAsync(entity.Id);
            scope.Complete();
            return new RoleDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                IsSystem = entity.IsSystem,
                PageIds = pageIds,
                UserCount = userCount,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
