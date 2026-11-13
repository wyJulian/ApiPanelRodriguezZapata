using MediatR;

namespace Application.Users.RecoverPassword
{
    public class RecoverPasswordCommand : IRequest<bool>
    {
        public required string Token { get; set; }
        public required string NewPassword { get; set; }
    }
}
