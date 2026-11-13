using Application.IServices;
using Domain.Users;
using FluentValidation;
using MediatR;

namespace Application.Users.ForgotPassword
{
    public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, bool>
    {
        private readonly IUserRepository _repository;
        private readonly IAccountEmails _emails;
        private readonly IValidator<ForgotPasswordCommand> _validator;

        public ForgotPasswordHandler(IUserRepository repository, IAccountEmails emails, IValidator<ForgotPasswordCommand> validator)
        {
            _repository = repository;
            _emails = emails;
            _validator = validator;
        }

        public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _repository.GetUserByEmailAsync(request.Email.Trim().ToLowerInvariant());
            if (user != null && user.IsActive && user.EmailConfirmed)
            {
                _emails.QueuePasswordRecovery(user);
            }

            return true;
        }
    }
}
