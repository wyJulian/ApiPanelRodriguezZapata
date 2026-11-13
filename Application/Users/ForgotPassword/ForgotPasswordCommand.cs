using MediatR;

namespace Application.Users.ForgotPassword
{
    public class ForgotPasswordCommand : IRequest<bool>
    {
        public required string Email { get; set; }
    }
}
