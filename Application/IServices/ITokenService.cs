using Domain.Users;

namespace Application.IServices
{
    public interface ITokenService
    {
        TimeSpan MaxSession { get; }

        (string Token, DateTime ExpiresAt) CreateToken(User user, DateTime sessionStart);
    }
}
