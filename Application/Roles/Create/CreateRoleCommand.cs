using Domain.Roles;
using MediatR;

namespace Application.Roles.Create
{
    public class CreateRoleCommand : IRequest<RoleDTO>
    {
        public required string Name { get; set; }
    }
}
