using Application.IServices;
using Domain.Users;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Application.Users.RequestEmailConfirmation
{
    public class RequestEmailConfirmationHandler : IRequestHandler<RequestEmailConfirmationCommand, EmailSendResult?>
    {
        private readonly IUserRepository _repository;
        private readonly IAccountEmails _emails;
        private readonly IValidator<RequestEmailConfirmationCommand> _validator;

        public RequestEmailConfirmationHandler(IUserRepository repository, IAccountEmails emails, IValidator<RequestEmailConfirmationCommand> validator)
        {
            _repository = repository;
            _emails = emails;
            _validator = validator;
        }

        public async Task<EmailSendResult?> Handle(RequestEmailConfirmationCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _repository.GetUserByIdAsync(request.CurrentUserId);
            if (user == null || !user.IsActive)
            {
                return null;
            }

            if (user.EmailConfirmed)
            {
                throw new ValidationException([new ValidationFailure(nameof(request.CurrentUserId), "The email is already confirmed.")]);
            }

            return await _emails.SendEmailConfirmationAsync(user);
        }
    }
}
