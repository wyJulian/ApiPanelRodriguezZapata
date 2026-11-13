using Domain.RolePermissions;
using Domain.Roles;
using Domain.UserRoles;
using MediatR;

namespace Application.Roles.GetAll
{
    public class GetAllRoleHandler : IRequestHandler<GetAllRoleQuery, List<RoleDTO>>
    {
        private readonly IRoleRepository _repository;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IUserRoleRepository _userRoleRepository;

        public GetAllRoleHandler(IRoleRepository repository, IRolePermissionRepository rolePermissionRepository, IUserRoleRepository userRoleRepository)
        {
            _repository = repository;
            _rolePermissionRepository = rolePermissionRepository;
            _userRoleRepository = userRoleRepository;
        }

        public async Task<List<RoleDTO>> Handle(GetAllRoleQuery request, CancellationToken cancellationToken)
        {
            var roles = await _repository.GetAllRolesAsync();
            var permissions = await _rolePermissionRepository.GetAllRolePermissionsAsync();
            var userRoles = await _userRoleRepository.GetAllUserRolesAsync();
            return roles.Select(x => new RoleDTO
            {
                Id = x.Id,
                Name = x.Name,
                IsSystem = x.IsSystem,
                PageIds = permissions.Where(p => p.RoleId == x.Id).Select(p => p.PageId).ToList(),
                UserCount = userRoles.Count(u => u.RoleId == x.Id),
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
