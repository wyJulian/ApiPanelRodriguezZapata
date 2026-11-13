using Domain.Users;
using MediatR;

namespace Application.Users.GetById
{
    public class GetUserByIdQuery : IRequest<UserDTO?>
    {
        public int Id { get; set; }
    }
}
