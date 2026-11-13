using Application.IServices;
using MediatR;

namespace Application.Users.RequestEmailConfirmation
{
    public class RequestEmailConfirmationCommand : IRequest<EmailSendResult?>
    {
        public int CurrentUserId { get; set; }
    }
}
