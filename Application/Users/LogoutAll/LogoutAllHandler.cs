using Domain.Users;
using MediatR;

namespace Application.Users.LogoutAll
{
    public class LogoutAllHandler : IRequestHandler<LogoutAllCommand, bool>
    {
        private readonly IUserRepository _repository;

        public LogoutAllHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(LogoutAllCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetUserByIdAsync(request.CurrentUserId);
            if (user == null)
            {
                return false;
            }

            user.TokenVersion++;
            await _repository.UpdateUserAsync(user);
            return true;
        }
    }
}
