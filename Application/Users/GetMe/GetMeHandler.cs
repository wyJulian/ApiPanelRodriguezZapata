using Domain.UserRoles;
using Domain.Users;
using MediatR;

namespace Application.Users.GetMe
{
    public class GetMeHandler : IRequestHandler<GetMeQuery, SessionUserDTO?>
    {
        private readonly IUserRepository _repository;
        private readonly IUserRoleRepository _userRoleRepository;

        public GetMeHandler(IUserRepository repository, IUserRoleRepository userRoleRepository)
        {
            _repository = repository;
            _userRoleRepository = userRoleRepository;
        }

        public async Task<SessionUserDTO?> Handle(GetMeQuery request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetUserByIdAsync(request.Id);
            if (user == null)
            {
                return null;
            }

            var roles = await _userRoleRepository.GetAllUserRolesAsync(user.Id);
            return new SessionUserDTO
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                EmailConfirmed = user.EmailConfirmed,
                Roles = roles.Select(x => x.RoleName).ToList()
            };
        }
    }
}
