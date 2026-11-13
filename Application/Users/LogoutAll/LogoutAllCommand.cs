using MediatR;

namespace Application.Users.LogoutAll
{
    public class LogoutAllCommand : IRequest<bool>
    {
        public int CurrentUserId { get; set; }
    }
}
