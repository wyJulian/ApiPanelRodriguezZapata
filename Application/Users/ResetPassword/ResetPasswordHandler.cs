using Domain.Users;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Users.ResetPassword
{
    public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, bool>
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher<User> _hasher;
        private readonly IValidator<ResetPasswordCommand> _validator;

        public ResetPasswordHandler(IUserRepository repository, IPasswordHasher<User> hasher, IValidator<ResetPasswordCommand> validator)
        {
            _repository = repository;
            _hasher = hasher;
            _validator = validator;
        }

        public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _repository.GetUserByIdAsync(request.Id);
            if (user == null)
            {
                return false;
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
            return true;
        }
    }
}
