using Domain.UserRoles;
using Domain.Users;
using MediatR;

namespace Application.Users.GetAll
{
    public class GetAllUserHandler : IRequestHandler<GetAllUserQuery, List<UserDTO>>
    {
        private readonly IUserRepository _repository;
        private readonly IUserRoleRepository _userRoleRepository;

        public GetAllUserHandler(IUserRepository repository, IUserRoleRepository userRoleRepository)
        {
            _repository = repository;
            _userRoleRepository = userRoleRepository;
        }

        public async Task<List<UserDTO>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {
            var users = await _repository.GetAllUsersAsync();
            var allRoles = await _userRoleRepository.GetAllUserRolesAsync();
            return users.Select(x =>
            {
                var roles = allRoles.Where(r => r.UserId == x.Id).ToList();
                return new UserDTO
                {
                    Id = x.Id,
                    Email = x.Email,
                    FirstName = x.FirstName,
                    MiddleName = x.MiddleName,
                    LastName = x.LastName,
                    SecondLastName = x.SecondLastName,
                    PhoneNumber = x.PhoneNumber,
                    RoleIds = roles.Select(r => r.RoleId).ToList(),
                    Roles = roles.Select(r => r.RoleName).ToList(),
                    IsActive = x.IsActive,
                    LastLoginDate = x.LastLoginDate,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate
                };
            }).ToList();
        }
    }
}
