using Domain.Roles;
using MediatR;

namespace Application.Roles.GetById
{
    public class GetRoleByIdQuery : IRequest<RoleDTO?>
    {
        public int Id { get; set; }
    }
}
