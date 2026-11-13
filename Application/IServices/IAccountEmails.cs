using Domain.Users;

namespace Application.IServices
{
    public interface IAccountEmails
    {
        Task<EmailSendResult> SendEmailConfirmationAsync(User user);

        Task<EmailSendResult> SendPasswordRecoveryAsync(User user);

        void QueuePasswordRecovery(User user);

        Task<EmailSendResult> SendPasswordChangedAsync(User user);
    }
}
