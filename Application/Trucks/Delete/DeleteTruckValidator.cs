using Domain.AccountsPayable;
using Domain.DocumentExpirations;
using Domain.Expenses;
using Domain.Incidents;
using Domain.Maintenances;
using Domain.MonthlyOperations;
using Domain.Trips;
using FluentValidation;
using FluentValidation.Results;
using Domain.Trucks;

namespace Application.Trucks.Delete
{
    public class DeleteTruckValidator : AbstractValidator<DeleteTruckCommand>
    {
        private readonly IMonthlyOperationRepository _monthlyOperationRepository;
        private readonly IMaintenanceRepository _maintenanceRepository;
        private readonly IIncidentRepository _incidentRepository;
        private readonly IDocumentExpirationRepository _documentExpirationRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IAccountPayableRepository _accountPayableRepository;

        public DeleteTruckValidator(IMonthlyOperationRepository monthlyOperationRepository, IMaintenanceRepository maintenanceRepository, IIncidentRepository incidentRepository, IDocumentExpirationRepository documentExpirationRepository, ITripRepository tripRepository, IExpenseRepository expenseRepository, IAccountPayableRepository accountPayableRepository)
        {
            _monthlyOperationRepository = monthlyOperationRepository;
            _maintenanceRepository = maintenanceRepository;
            _incidentRepository = incidentRepository;
            _documentExpirationRepository = documentExpirationRepository;
            _tripRepository = tripRepository;
            _expenseRepository = expenseRepository;
            _accountPayableRepository = accountPayableRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _monthlyOperationRepository.CountByTruckIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (registros de operación mensual: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _maintenanceRepository.CountByTruckIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (trabajos mecánicos: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _incidentRepository.CountByTruckIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (novedades: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _documentExpirationRepository.CountByTruckIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (documentos con vencimiento: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _tripRepository.CountByTruckIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (viajes: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _expenseRepository.CountByTruckIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (gastos: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _accountPayableRepository.CountByTruckIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (cuentas por pagar: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });
        }
    }
}
