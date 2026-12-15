using Domain.Clients;
using Domain.Worksites;
using FluentValidation;

namespace Application.Worksites.Update
{
    public class UpdateWorksiteValidator : AbstractValidator<UpdateWorksiteCommand>
    {
        private readonly IClientRepository _clientRepository;

        public UpdateWorksiteValidator(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró el cliente (código {x.ClientId}).");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Location)
                .MaximumLength(200);

            RuleFor(x => x.Contact)
                .MaximumLength(150);

            RuleFor(x => x.Phone)
                .MaximumLength(30);

            RuleFor(x => x.Email)
                .MaximumLength(150)
                .EmailAddress().WithMessage("El correo no es válido.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.ChargeType)
                .Must(v => new[] { "material", "km", "trip" }.Contains(v))
                .WithMessage("El formato de cobro debe ser por material, por km o por viaje.");

            RuleFor(x => x.KmTariff)
                .NotNull()
                .GreaterThan(0)
                .When(x => x.ChargeType == "km")
                .WithMessage("La tarifa por km debe ser mayor que cero cuando la obra se cobra por km.");

            RuleFor(x => x.DefaultKm)
                .GreaterThan(0)
                .When(x => x.DefaultKm.HasValue);

            RuleFor(x => x.TripPrice)
                .NotNull()
                .GreaterThan(0)
                .When(x => x.ChargeType == "trip")
                .WithMessage("El valor del viaje debe ser mayor que cero cuando la obra se cobra por viaje.");

            RuleFor(x => x.Status)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Status)
                .Must(v => new[] { "active", "finished" }.Contains(v))
                .WithMessage("El estado debe ser activa o terminada.");
        }
    }
}
