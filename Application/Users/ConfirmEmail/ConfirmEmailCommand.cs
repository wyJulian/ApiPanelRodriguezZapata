using MediatR;

namespace Application.Users.ConfirmEmail
{
    public class ConfirmEmailCommand : IRequest<bool>
    {
        public int CurrentUserId { get; set; }
        public required string Token { get; set; }
    }
}
