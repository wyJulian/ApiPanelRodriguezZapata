using MediatR;

namespace Application.Users.Login
{
    public class LoginCommand : IRequest<LoginResultDTO>
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
