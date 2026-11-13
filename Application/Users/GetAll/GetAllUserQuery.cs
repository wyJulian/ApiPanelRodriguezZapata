using Domain.Users;
using MediatR;

namespace Application.Users.GetAll
{
    public class GetAllUserQuery : IRequest<List<UserDTO>>
    {
    }
}
