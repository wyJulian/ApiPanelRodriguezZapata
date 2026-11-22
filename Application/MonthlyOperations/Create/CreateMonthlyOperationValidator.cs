using Domain.MonthlyOperations;
using Domain.Trucks;
using FluentValidation;

namespace Application.MonthlyOperations.Create
{
    public class CreateMonthlyOperationValidator : AbstractValidator<CreateMonthlyOperationCommand>
    {
        private readonly IMonthlyOperationRepository _repository;
        private readonly ITruckRepository _truckRepository;

        public CreateMonthlyOperationValidator(IMonthlyOperationRepository repository, ITruckRepository truckRepository)
        {
            _repository = repository;
            _truckRepository = truckRepository;

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró la volqueta (código {x.TruckId}).");

            RuleFor(x => x.StartKm)
                .GreaterThanOrEqualTo(0)
                .When(x => x.StartKm.HasValue);

            RuleFor(x => x.EndKm)
                .GreaterThanOrEqualTo(0)
                .When(x => x.EndKm.HasValue);

            RuleFor(x => x.Gallons)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Gallons.HasValue);

            RuleFor(x => x.Days)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Days.HasValue);

            RuleFor(x => x.Hours)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Hours.HasValue);

            RuleFor(x => x.Month)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByTruckIdAndMonthAsync(cmd.TruckId, cmd.Month, null))
                .WithMessage("Ya existe un registro de operación mensual de esta volqueta para ese mes.");
        }
    }
}
