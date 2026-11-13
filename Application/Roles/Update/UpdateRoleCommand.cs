using Domain.Roles;
using MediatR;

namespace Application.Roles.Update
{
    public class UpdateRoleCommand : IRequest<RoleDTO?>
    {
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}
