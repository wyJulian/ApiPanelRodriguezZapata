namespace Application.IServices
{
    public interface IEmailSender
    {
        Task SendAsync(EmailMessage message);
    }
}
