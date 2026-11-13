using Application.IServices;
using Domain.Users;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Domain.UserRoles;
using System.Transactions;

namespace Application.Users.Create
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDTO>
    {
        private readonly IUserRepository _repository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IPasswordHasher<User> _hasher;
        private readonly IAccountEmails _emails;
        private readonly IValidator<CreateUserCommand> _validator;

        public CreateUserHandler(IUserRepository repository, IUserRoleRepository userRoleRepository, IPasswordHasher<User> hasher, IAccountEmails emails, IValidator<CreateUserCommand> validator)
        {
            _repository = repository;
            _userRoleRepository = userRoleRepository;
            _hasher = hasher;
            _emails = emails;
            _validator = validator;
        }

        public async Task<UserDTO> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = new User
            {
                Email = request.Email.Trim().ToLowerInvariant(),
                FirstName = request.FirstName.Trim(),
                MiddleName = string.IsNullOrWhiteSpace(request.MiddleName) ? null : request.MiddleName.Trim(),
                LastName = request.LastName.Trim(),
                SecondLastName = string.IsNullOrWhiteSpace(request.SecondLastName) ? null : request.SecondLastName.Trim(),
                PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
                PasswordHash = "",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            user.PasswordHash = _hasher.HashPassword(user, request.Password);

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var created = await _repository.AddUserAsync(user);
            foreach (var roleId in request.RoleIds.Distinct())
            {
                await _userRoleRepository.AddUserRoleAsync(new UserRole { UserId = created.Id, RoleId = roleId, CreatedDate = DateTime.UtcNow });
            }

            var roles = await _userRoleRepository.GetAllUserRolesAsync(created.Id);
            scope.Complete();
            await _emails.SendEmailConfirmationAsync(created);
            return new UserDTO
            {
                Id = created.Id,
                Email = created.Email,
                FirstName = created.FirstName,
                MiddleName = created.MiddleName,
                LastName = created.LastName,
                SecondLastName = created.SecondLastName,
                PhoneNumber = created.PhoneNumber,
                RoleIds = roles.Select(x => x.RoleId).ToList(),
                Roles = roles.Select(x => x.RoleName).ToList(),
                IsActive = created.IsActive,
                LastLoginDate = created.LastLoginDate,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
