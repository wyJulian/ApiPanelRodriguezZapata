using Domain.Roles;
using MediatR;

namespace Application.Roles.GetAll
{
    public class GetAllRoleQuery : IRequest<List<RoleDTO>>
    {
    }
}
