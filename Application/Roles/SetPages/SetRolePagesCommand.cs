using Domain.Roles;
using MediatR;

namespace Application.Roles.SetPages
{
    public class SetRolePagesCommand : IRequest<RoleDTO?>
    {
        public int Id { get; set; }
        public List<int> PageIds { get; set; } = new();
    }
}
