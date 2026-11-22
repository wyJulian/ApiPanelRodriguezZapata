using Application.IServices;
using Application.Users.Login;
using Domain.Users;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Domain.UserRoles;

namespace Application.Users.ChangePassword
{
    public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, LoginResultDTO>
    {
        private readonly IUserRepository _repository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IPasswordHasher<User> _hasher;
        private readonly ITokenService _tokens;
        private readonly IAccountEmails _emails;
        private readonly IValidator<ChangePasswordCommand> _validator;

        public ChangePasswordHandler(IUserRepository repository, IUserRoleRepository userRoleRepository, IPasswordHasher<User> hasher, ITokenService tokens, IAccountEmails emails, IValidator<ChangePasswordCommand> validator)
        {
            _repository = repository;
            _userRoleRepository = userRoleRepository;
            _hasher = hasher;
            _tokens = tokens;
            _emails = emails;
            _validator = validator;
        }

        public async Task<LoginResultDTO> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _repository.GetUserByIdAsync(request.CurrentUserId);
            if (user == null)
            {
                return new LoginResultDTO { Error = "La cuenta no existe." };
            }

            if (AccountLock.IsLocked(user))
            {
                return new LoginResultDTO { IsLocked = true, Error = "Demasiados intentos fallidos. Espera 5 minutos e inténtalo de nuevo." };
            }

            if (_hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed)
            {
                AccountLock.RegisterFailure(user);
                await _repository.UpdateUserAsync(user);
                return new LoginResultDTO { Error = "Tu contraseña actual es incorrecta." };
            }

            if (string.Equals(request.NewPassword, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException([new ValidationFailure(nameof(request.NewPassword), "La contraseña no puede ser igual al correo.")]);
            }

            user.PasswordHash = _hasher.HashPassword(user, request.NewPassword);
            user.TokenVersion++;
            AccountLock.Reset(user);
            user.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateUserAsync(user);
            await _emails.SendPasswordChangedAsync(user);

            var roles = await _userRoleRepository.GetAllUserRolesAsync(user.Id);
            var sessionStart = DateTime.UtcNow;
            var (token, expiresAt) = _tokens.CreateToken(user, sessionStart);
            return new LoginResultDTO
            {
                Token = token,
                ExpiresAt = expiresAt,
                SessionEndsAt = sessionStart + _tokens.MaxSession,
                User = new SessionUserDTO
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    EmailConfirmed = user.EmailConfirmed,
                    Roles = roles.Select(x => x.RoleName).ToList()
                }
            };
        }
    }
}
