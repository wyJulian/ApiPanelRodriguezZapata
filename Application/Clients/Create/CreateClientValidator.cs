using Domain.Clients;
using FluentValidation;

namespace Application.Clients.Create
{
    public class CreateClientValidator : AbstractValidator<CreateClientCommand>
    {
        private readonly IClientRepository _repository;

        public CreateClientValidator(IClientRepository repository)
        {
            _repository = repository;

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByNameAsync(v, null))
                .WithMessage(x => $"A Client with Name '{x.Name}' already exists.");

            RuleFor(x => x.TaxId)
                .MaximumLength(30);

            RuleFor(x => x.Phone)
                .MaximumLength(30);

            RuleFor(x => x.Email)
                .MaximumLength(150)
                .EmailAddress().WithMessage("The email is not valid.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));
        }
    }
}
