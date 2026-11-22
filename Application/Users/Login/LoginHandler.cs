using Application.IServices;
using Domain.Users;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Domain.UserRoles;

namespace Application.Users.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, LoginResultDTO>
    {
        private const string BadCredentials = "Correo o contraseña incorrectos.";

        private readonly IUserRepository _repository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IPasswordHasher<User> _hasher;
        private readonly ITokenService _tokens;
        private readonly IValidator<LoginCommand> _validator;

        public LoginHandler(IUserRepository repository, IUserRoleRepository userRoleRepository, IPasswordHasher<User> hasher, ITokenService tokens, IValidator<LoginCommand> validator)
        {
            _repository = repository;
            _userRoleRepository = userRoleRepository;
            _hasher = hasher;
            _tokens = tokens;
            _validator = validator;
        }

        public async Task<LoginResultDTO> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _repository.GetUserByEmailAsync(request.Email.Trim().ToLowerInvariant());
            if (user == null || !user.IsActive)
            {
                _hasher.HashPassword(new User { Email = "-", FirstName = "-", LastName = "-", PasswordHash = "-" }, request.Password);
                return new LoginResultDTO { Error = BadCredentials };
            }

            if (AccountLock.IsLocked(user))
            {
                return new LoginResultDTO { IsLocked = true, Error = "Demasiados intentos fallidos. Espera 5 minutos e inténtalo de nuevo." };
            }

            var verification = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verification == PasswordVerificationResult.Failed)
            {
                AccountLock.RegisterFailure(user);
                await _repository.UpdateUserAsync(user);
                return new LoginResultDTO { Error = BadCredentials };
            }

            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _hasher.HashPassword(user, request.Password);
            }

            AccountLock.Reset(user);
            user.LastLoginDate = DateTime.UtcNow;
            await _repository.UpdateUserAsync(user);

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
