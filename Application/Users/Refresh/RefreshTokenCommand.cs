using Application.Users.Login;
using MediatR;

namespace Application.Users.Refresh
{
    public class RefreshTokenCommand : IRequest<LoginResultDTO>
    {
        public int CurrentUserId { get; set; }
        public DateTime? SessionStart { get; set; }
    }
}
