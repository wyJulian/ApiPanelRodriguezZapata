using Domain.Clients;
using Domain.Trips;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;

namespace Application.Trips.Update
{
    public class UpdateTripValidator : AbstractValidator<UpdateTripCommand>
    {
        private readonly ITripRepository _repository;
        private readonly ITruckRepository _truckRepository;
        private readonly ITripCalculator _calculator;
        private readonly IClientRepository _clientRepository;
        private readonly IWorksiteRepository _worksiteRepository;

        public UpdateTripValidator(ITripRepository repository, ITruckRepository truckRepository, IClientRepository clientRepository, IWorksiteRepository worksiteRepository, ITripCalculator calculator)
        {
            _repository = repository;
            _truckRepository = truckRepository;
            _calculator = calculator;
            _clientRepository = clientRepository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetTripByIdAsync(id);
                if (current != null && (current.BillingStatementId.HasValue || current.InvoiceId.HasValue))
                {
                    context.AddFailure("No se puede modificar: el viaje ya está en una relación o factura.");
                }
            });

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró la volqueta (código {x.TruckId}).");

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró el cliente (código {x.ClientId}).");

            RuleFor(x => x.WorksiteId)
                .NotNull()
                .WithMessage("La obra es obligatoria.");

            RuleFor(x => x.WorksiteId)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id!.Value) != null)
                .WithMessage(x => $"No se encontró la obra (código {x.WorksiteId}).")
                .When(x => x.WorksiteId.HasValue);

            RuleFor(x => x.BillingStatementId)
                .Null()
                .WithMessage("El viaje se liga a una relación desde la relación.");

            RuleFor(x => x.InvoiceId)
                .Null()
                .WithMessage("El viaje se liga a una factura desde Cartera.");

            RuleFor(x => x.Type)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Type)
                .Must(v => new[] { "material", "dump" }.Contains(v))
                .WithMessage("El tipo debe ser material o botadero.");

            RuleFor(x => x.ReceiptNumber)
                .MaximumLength(50);

            RuleFor(x => x.DispatchNote)
                .MaximumLength(50);

            RuleFor(x => x.Material)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Unit)
                .Must(v => new[] { "m3", "ton" }.Contains(v))
                .WithMessage("La unidad debe ser m³ o toneladas.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0);

            RuleFor(x => x.Km)
                .GreaterThan(0)
                .When(x => x.Km.HasValue);

            RuleFor(x => x.PricePerM3)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.TripValue)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x).CustomAsync(async (x, context, ct) =>
            {
                var calculation = await _calculator.CalculateAsync(x.WorksiteId!.Value, x.Material, x.Unit, x.Quantity, x.Km, x.PricePerM3, x.TripValue);
                if (calculation.Error != null)
                {
                    context.AddFailure(calculation.Error);
                }
            })
            .When(x => x.WorksiteId.HasValue && x.Quantity > 0 && !string.IsNullOrWhiteSpace(x.Material) && new[] { "m3", "ton" }.Contains(x.Unit) && (!x.Km.HasValue || x.Km > 0));
        }
    }
}
