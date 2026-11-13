using Domain.Expenses;
using Domain.Maintenances;
using Domain.Trucks;
using FluentValidation;

namespace Application.Maintenances.Update
{
    public class UpdateMaintenanceValidator : AbstractValidator<UpdateMaintenanceCommand>
    {
        private readonly ITruckRepository _truckRepository;
        private readonly IExpenseRepository _expenseRepository;

        public UpdateMaintenanceValidator(ITruckRepository truckRepository, IExpenseRepository expenseRepository)
        {
            _truckRepository = truckRepository;
            _expenseRepository = expenseRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Maintenance ID must be greater than 0.");

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"The Truck record {x.TruckId} does not exist.");

            RuleFor(x => x.Km)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Km.HasValue);

            RuleFor(x => x.Type)
                .NotEmpty()
                .MaximumLength(1);

            RuleFor(x => x.Type)
                .Must(v => new[] { "P", "C" }.Contains(v))
                .WithMessage("Type must be one of: P, C.");

            RuleFor(x => x.System)
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.Parts)
                .MaximumLength(500);

            RuleFor(x => x.Workshop)
                .MaximumLength(150);

            RuleFor(x => x.Amount)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.ScheduledActivity)
                .MaximumLength(150);

            RuleFor(x => x.ExpenseId)
                .MustAsync(async (id, ct) => await _expenseRepository.GetExpenseByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Expense record {x.ExpenseId} does not exist.")
                .When(x => x.ExpenseId.HasValue);
        }
    }
}
