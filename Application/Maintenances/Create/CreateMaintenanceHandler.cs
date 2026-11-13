using Domain.Expenses;
using Domain.Maintenances;
using Domain.Trucks;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.TruckScheduledMaintenances;

namespace Application.Maintenances.Create
{
    public class CreateMaintenanceHandler : IRequestHandler<CreateMaintenanceCommand, MaintenanceDTO>
    {
        private readonly IMaintenanceRepository _repository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly ITruckScheduledMaintenanceRepository _scheduledMaintenanceRepository;
        private readonly IValidator<CreateMaintenanceCommand> _validator;

        public CreateMaintenanceHandler(IMaintenanceRepository repository, IExpenseRepository expenseRepository, ITruckRepository truckRepository, ITruckScheduledMaintenanceRepository scheduledMaintenanceRepository, IValidator<CreateMaintenanceCommand> validator)
        {
            _repository = repository;
            _expenseRepository = expenseRepository;
            _truckRepository = truckRepository;
            _scheduledMaintenanceRepository = scheduledMaintenanceRepository;
            _validator = validator;
        }

        public async Task<MaintenanceDTO> Handle(CreateMaintenanceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var expenseId = request.ExpenseId;
            if (request.RegisterExpense && request.Amount > 0)
            {
                var kind = request.Type == "C" ? "Correctivo" : "Preventivo";
                var expenseDescription = string.IsNullOrWhiteSpace(request.System) ? $"{kind}: {request.Description}" : $"{kind} · {request.System}: {request.Description}";
                if (expenseDescription.Length > 500)
                {
                    expenseDescription = expenseDescription[..500];
                }
                var expense = await _expenseRepository.AddExpenseAsync(new Expense
                {
                    Date = request.Date,
                    TruckId = request.TruckId,
                    Category = "Mantenimiento",
                    Description = expenseDescription,
                    Supplier = request.Workshop,
                    Amount = request.Amount,
                    CreatedDate = DateTime.UtcNow
                });
                expenseId = expense.Id;
            }

            if (request.Km != null)
            {
                var truck = await _truckRepository.GetTruckByIdAsync(request.TruckId);
                if (truck != null && request.Km > (truck.CurrentKm ?? 0))
                {
                    truck.CurrentKm = request.Km;
                    truck.ModifiedDate = DateTime.UtcNow;
                    await _truckRepository.UpdateTruckAsync(truck);
                }

                if (!string.IsNullOrWhiteSpace(request.ScheduledActivity))
                {
                    var scheduled = (await _scheduledMaintenanceRepository.GetAllTruckScheduledMaintenancesAsync(request.TruckId))
                        .FirstOrDefault(x => string.Equals(x.Activity, request.ScheduledActivity, StringComparison.OrdinalIgnoreCase));
                    if (scheduled != null)
                    {
                        scheduled.LastKm = request.Km;
                        if (scheduled.IntervalKm != null)
                        {
                            scheduled.NextKm = request.Km + scheduled.IntervalKm;
                        }

                        scheduled.ModifiedDate = DateTime.UtcNow;
                        await _scheduledMaintenanceRepository.UpdateTruckScheduledMaintenanceAsync(scheduled);
                    }
                }
            }

            var entity = new Maintenance
            {
                TruckId = request.TruckId,
                Date = request.Date,
                Km = request.Km,
                Type = request.Type,
                System = request.System,
                Description = request.Description,
                Parts = request.Parts,
                Workshop = request.Workshop,
                Amount = request.Amount,
                ScheduledActivity = request.ScheduledActivity,
                ExpenseId = expenseId,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddMaintenanceAsync(entity);
            scope.Complete();
            return new MaintenanceDTO
            {
                Id = created.Id,
                TruckId = created.TruckId,
                Date = created.Date,
                Km = created.Km,
                Type = created.Type,
                System = created.System,
                Description = created.Description,
                Parts = created.Parts,
                Workshop = created.Workshop,
                Amount = created.Amount,
                ScheduledActivity = created.ScheduledActivity,
                ExpenseId = created.ExpenseId,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
