using Domain.Users;

namespace Application.IServices
{
    public interface ITokenService
    {
        TimeSpan MaxSession { get; }

        (string Token, DateTime ExpiresAt) CreateToken(User user, DateTime sessionStart);

        string CreateActionToken(User user, string purpose, TimeSpan lifetime);

        ActionToken? ReadActionToken(string token, string purpose);
    }
}
