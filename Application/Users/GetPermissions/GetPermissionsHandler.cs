using Domain.UserRoles;
using MediatR;

namespace Application.Users.GetPermissions
{
    public class GetPermissionsHandler : IRequestHandler<GetPermissionsQuery, PermissionsDTO>
    {
        private readonly IUserRoleRepository _userRoleRepository;

        public GetPermissionsHandler(IUserRoleRepository userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }

        public async Task<PermissionsDTO> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
        {
            var access = await _userRoleRepository.GetAccessByUserIdAsync(request.UserId);
            return new PermissionsDTO { Pages = access.Routes };
        }
    }
}
