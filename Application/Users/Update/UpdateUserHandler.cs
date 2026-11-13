using Domain.Users;
using FluentValidation;
using MediatR;
using Domain.UserRoles;
using System.Transactions;

namespace Application.Users.Update
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserDTO?>
    {
        private readonly IUserRepository _repository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IValidator<UpdateUserCommand> _validator;

        public UpdateUserHandler(IUserRepository repository, IUserRoleRepository userRoleRepository, IValidator<UpdateUserCommand> validator)
        {
            _repository = repository;
            _userRoleRepository = userRoleRepository;
            _validator = validator;
        }

        public async Task<UserDTO?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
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

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var roleIds = request.RoleIds.Distinct().ToList();
            var currentRoles = await _userRoleRepository.GetAllUserRolesAsync(user.Id);
            if (!currentRoles.Select(x => x.RoleId).OrderBy(x => x).SequenceEqual(roleIds.OrderBy(x => x)))
            {
                user.TokenVersion++;
                await _userRoleRepository.DeleteByUserIdAsync(user.Id);
                foreach (var roleId in roleIds)
                {
                    await _userRoleRepository.AddUserRoleAsync(new UserRole { UserId = user.Id, RoleId = roleId, CreatedDate = DateTime.UtcNow });
                }
            }

            user.FirstName = request.FirstName.Trim();
            user.MiddleName = string.IsNullOrWhiteSpace(request.MiddleName) ? null : request.MiddleName.Trim();
            user.LastName = request.LastName.Trim();
            user.SecondLastName = string.IsNullOrWhiteSpace(request.SecondLastName) ? null : request.SecondLastName.Trim();
            user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
            user.IsActive = request.IsActive;
            user.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateUserAsync(user);
            var roles = await _userRoleRepository.GetAllUserRolesAsync(updated.Id);
            scope.Complete();
            return new UserDTO
            {
                Id = updated.Id,
                Email = updated.Email,
                FirstName = updated.FirstName,
                MiddleName = updated.MiddleName,
                LastName = updated.LastName,
                SecondLastName = updated.SecondLastName,
                PhoneNumber = updated.PhoneNumber,
                RoleIds = roles.Select(x => x.RoleId).ToList(),
                Roles = roles.Select(x => x.RoleName).ToList(),
                IsActive = updated.IsActive,
                LastLoginDate = updated.LastLoginDate,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
