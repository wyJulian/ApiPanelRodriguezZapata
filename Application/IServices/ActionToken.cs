namespace Application.IServices
{
    public class ActionToken
    {
        public int UserId { get; init; }
        public required string Email { get; init; }
        public int TokenVersion { get; init; }
    }
}
