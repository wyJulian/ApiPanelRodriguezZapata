using Domain.Expenses;
using Domain.Maintenances;
using Domain.Trucks;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.TruckScheduledMaintenances;

namespace Application.Maintenances.Update
{
    public class UpdateMaintenanceHandler : IRequestHandler<UpdateMaintenanceCommand, MaintenanceDTO?>
    {
        private readonly IMaintenanceRepository _repository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly ITruckScheduledMaintenanceRepository _scheduledMaintenanceRepository;
        private readonly IValidator<UpdateMaintenanceCommand> _validator;

        public UpdateMaintenanceHandler(IMaintenanceRepository repository, IExpenseRepository expenseRepository, ITruckRepository truckRepository, ITruckScheduledMaintenanceRepository scheduledMaintenanceRepository, IValidator<UpdateMaintenanceCommand> validator)
        {
            _repository = repository;
            _expenseRepository = expenseRepository;
            _truckRepository = truckRepository;
            _scheduledMaintenanceRepository = scheduledMaintenanceRepository;
            _validator = validator;
        }

        public async Task<MaintenanceDTO?> Handle(UpdateMaintenanceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetMaintenanceByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            entity.TruckId = request.TruckId;
            entity.Date = request.Date;
            entity.Km = request.Km;
            entity.Type = request.Type;
            entity.System = request.System;
            entity.Description = request.Description;
            entity.Parts = request.Parts;
            entity.Workshop = request.Workshop;
            entity.Amount = request.Amount;
            entity.ScheduledActivity = request.ScheduledActivity;
            entity.ModifiedDate = DateTime.UtcNow;

            if (entity.ExpenseId != null)
            {
                var expense = await _expenseRepository.GetExpenseByIdAsync(entity.ExpenseId.Value);
                if (expense != null)
                {
                    var kind = request.Type == "C" ? "Correctivo" : "Preventivo";
                    var expenseDescription = string.IsNullOrWhiteSpace(request.System) ? $"{kind}: {request.Description}" : $"{kind} · {request.System}: {request.Description}";
                    if (expenseDescription.Length > 500)
                    {
                        expenseDescription = expenseDescription[..500];
                    }
                    expense.Date = request.Date;
                    expense.TruckId = request.TruckId;
                    expense.Description = expenseDescription;
                    expense.Supplier = request.Workshop;
                    expense.Amount = request.Amount;
                    expense.ModifiedDate = DateTime.UtcNow;
                    await _expenseRepository.UpdateExpenseAsync(expense);
                }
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

            var updated = await _repository.UpdateMaintenanceAsync(entity);
            scope.Complete();
            return new MaintenanceDTO
            {
                Id = updated.Id,
                TruckId = updated.TruckId,
                Date = updated.Date,
                Km = updated.Km,
                Type = updated.Type,
                System = updated.System,
                Description = updated.Description,
                Parts = updated.Parts,
                Workshop = updated.Workshop,
                Amount = updated.Amount,
                ScheduledActivity = updated.ScheduledActivity,
                ExpenseId = updated.ExpenseId,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
