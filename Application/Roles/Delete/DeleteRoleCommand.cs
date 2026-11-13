using MediatR;

namespace Application.Roles.Delete
{
    public class DeleteRoleCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
