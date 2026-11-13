using Domain.Maintenances;
using MediatR;

namespace Application.Maintenances.Create
{
    public class CreateMaintenanceCommand : IRequest<MaintenanceDTO>
    {
        public int TruckId { get; set; }
        public DateOnly Date { get; set; }
        public int? Km { get; set; }
        public required string Type { get; set; }
        public string? System { get; set; }
        public required string Description { get; set; }
        public string? Parts { get; set; }
        public string? Workshop { get; set; }
        public decimal Amount { get; set; }
        public string? ScheduledActivity { get; set; }
        public int? ExpenseId { get; set; }
        public bool RegisterExpense { get; set; }
    }
}
