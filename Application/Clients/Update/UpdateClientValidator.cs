using Domain.Clients;
using FluentValidation;

namespace Application.Clients.Update
{
    public class UpdateClientValidator : AbstractValidator<UpdateClientCommand>
    {
        private readonly IClientRepository _repository;

        public UpdateClientValidator(IClientRepository repository)
        {
            _repository = repository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByNameAsync(v, cmd.Id))
                .WithMessage(x => $"Ya existe un cliente con el nombre '{x.Name}'.");

            RuleFor(x => x.TaxId)
                .MaximumLength(30);

            RuleFor(x => x.Phone)
                .MaximumLength(30);

            RuleFor(x => x.Email)
                .MaximumLength(150)
                .EmailAddress().WithMessage("El correo no es válido.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));
        }
    }
}
