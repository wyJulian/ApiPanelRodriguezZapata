using Domain.UserRoles;
using MediatR;

namespace Application.Users.GetPermissions
{
    public class GetPermissionsQuery : IRequest<PermissionsDTO>
    {
        public int UserId { get; set; }
    }
}
