using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.Compose
{
    public class ComposeBillingStatementCommand : IRequest<BillingStatementDTO>
    {
        public int ClientId { get; set; }
        public DateOnly Date { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public List<ComposeBillingStatementTrip> Trips { get; set; } = new();
    }

    public class ComposeBillingStatementTrip
    {
        public DateOnly Date { get; set; }
        public int TruckId { get; set; }
        public int? WorksiteId { get; set; }
        public required string Type { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? DispatchNote { get; set; }
        public required string Material { get; set; }
        public decimal VolumeM3 { get; set; }
        public decimal PricePerM3 { get; set; }
        public bool IsManualPrice { get; set; }
    }
}
