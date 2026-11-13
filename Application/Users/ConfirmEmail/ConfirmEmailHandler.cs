using Application.IServices;
using Domain.Users;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Application.Users.ConfirmEmail
{
    public class ConfirmEmailHandler : IRequestHandler<ConfirmEmailCommand, bool>
    {
        private readonly IUserRepository _repository;
        private readonly ITokenService _tokens;
        private readonly IValidator<ConfirmEmailCommand> _validator;

        public ConfirmEmailHandler(IUserRepository repository, ITokenService tokens, IValidator<ConfirmEmailCommand> validator)
        {
            _repository = repository;
            _tokens = tokens;
            _validator = validator;
        }

        public async Task<bool> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var payload = _tokens.ReadActionToken(request.Token, "confirm-email");
            var user = payload != null && payload.UserId == request.CurrentUserId ? await _repository.GetUserByIdAsync(payload.UserId) : null;
            if (user == null || !user.IsActive || !string.Equals(user.Email, payload!.Email, StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException([new ValidationFailure(nameof(request.Token), "The link is invalid or has expired.")]);
            }

            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                user.ModifiedDate = DateTime.UtcNow;
                await _repository.UpdateUserAsync(user);
            }

            return true;
        }
    }
}
