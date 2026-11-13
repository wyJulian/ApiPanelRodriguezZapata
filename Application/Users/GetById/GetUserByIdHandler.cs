using Domain.Users;
using FluentValidation;
using MediatR;
using Domain.UserRoles;

namespace Application.Users.GetById
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDTO?>
    {
        private readonly IUserRepository _repository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IValidator<GetUserByIdQuery> _validator;

        public GetUserByIdHandler(IUserRepository repository, IUserRoleRepository userRoleRepository, IValidator<GetUserByIdQuery> validator)
        {
            _repository = repository;
            _userRoleRepository = userRoleRepository;
            _validator = validator;
        }

        public async Task<UserDTO?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _repository.GetUserByIdAsync(request.Id);
            if (user == null)
            {
                return null;
            }

            var roles = await _userRoleRepository.GetAllUserRolesAsync(user.Id);
            return new UserDTO
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                SecondLastName = user.SecondLastName,
                PhoneNumber = user.PhoneNumber,
                RoleIds = roles.Select(x => x.RoleId).ToList(),
                Roles = roles.Select(x => x.RoleName).ToList(),
                IsActive = user.IsActive,
                LastLoginDate = user.LastLoginDate,
                CreatedDate = user.CreatedDate,
                ModifiedDate = user.ModifiedDate
            };
        }
    }
}
