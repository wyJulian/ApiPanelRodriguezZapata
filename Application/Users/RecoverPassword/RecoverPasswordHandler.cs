using Application.IServices;
using Domain.Users;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Users.RecoverPassword
{
    public class RecoverPasswordHandler : IRequestHandler<RecoverPasswordCommand, bool>
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher<User> _hasher;
        private readonly ITokenService _tokens;
        private readonly IAccountEmails _emails;
        private readonly IValidator<RecoverPasswordCommand> _validator;

        public RecoverPasswordHandler(IUserRepository repository, IPasswordHasher<User> hasher, ITokenService tokens, IAccountEmails emails, IValidator<RecoverPasswordCommand> validator)
        {
            _repository = repository;
            _hasher = hasher;
            _tokens = tokens;
            _emails = emails;
            _validator = validator;
        }

        public async Task<bool> Handle(RecoverPasswordCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var payload = _tokens.ReadActionToken(request.Token, "password-recovery");
            var user = payload != null ? await _repository.GetUserByIdAsync(payload.UserId) : null;
            if (user == null || !user.IsActive || !user.EmailConfirmed || user.TokenVersion != payload!.TokenVersion || !string.Equals(user.Email, payload.Email, StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException([new ValidationFailure(nameof(request.Token), "The link is invalid or has expired.")]);
            }

            if (string.Equals(request.NewPassword, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException([new ValidationFailure(nameof(request.NewPassword), "The password cannot be the same as the email.")]);
            }

            user.PasswordHash = _hasher.HashPassword(user, request.NewPassword);
            user.TokenVersion++;
            AccountLock.Reset(user);
            user.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateUserAsync(user);

            await _emails.SendPasswordChangedAsync(user);
            return true;
        }
    }
}
