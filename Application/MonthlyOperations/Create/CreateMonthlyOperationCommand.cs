using Domain.MonthlyOperations;
using MediatR;

namespace Application.MonthlyOperations.Create
{
    public class CreateMonthlyOperationCommand : IRequest<MonthlyOperationDTO>
    {
        public int TruckId { get; set; }
        public DateOnly Month { get; set; }
        public int? StartKm { get; set; }
        public int? EndKm { get; set; }
        public decimal? Gallons { get; set; }
        public int? Days { get; set; }
        public decimal? Hours { get; set; }
    }
}
