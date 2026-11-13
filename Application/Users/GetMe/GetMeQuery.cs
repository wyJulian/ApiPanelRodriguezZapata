using Domain.Users;
using MediatR;

namespace Application.Users.GetMe
{
    public class GetMeQuery : IRequest<SessionUserDTO?>
    {
        public int Id { get; set; }
    }
}
