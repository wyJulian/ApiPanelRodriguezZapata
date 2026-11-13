namespace Application.IServices
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string template, IReadOnlyDictionary<string, string> values);
    }
}
