using Application.IServices;
using Application.Users.Login;
using Domain.Users;
using MediatR;

namespace Application.Users.Refresh
{
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, LoginResultDTO>
    {
        private readonly IUserRepository _repository;
        private readonly ITokenService _tokens;

        public RefreshTokenHandler(IUserRepository repository, ITokenService tokens)
        {
            _repository = repository;
            _tokens = tokens;
        }

        public async Task<LoginResultDTO> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetUserByIdAsync(request.CurrentUserId);
            if (user == null || !user.IsActive)
            {
                return new LoginResultDTO { Error = "The session is no longer valid." };
            }

            if (request.SessionStart == null || DateTime.UtcNow - request.SessionStart > _tokens.MaxSession)
            {
                return new LoginResultDTO { Error = "The maximum session time was reached. Log in again." };
            }

            var (token, expiresAt) = _tokens.CreateToken(user, request.SessionStart.Value);
            return new LoginResultDTO { Token = token, ExpiresAt = expiresAt, SessionEndsAt = request.SessionStart.Value + _tokens.MaxSession };
        }
    }
}
