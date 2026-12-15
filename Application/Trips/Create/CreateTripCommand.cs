using Domain.Trips;
using MediatR;

namespace Application.Trips.Create
{
    public class CreateTripCommand : IRequest<TripDTO>
    {
        public DateOnly Date { get; set; }
        public int TruckId { get; set; }
        public int ClientId { get; set; }
        public int? WorksiteId { get; set; }
        public int? BillingStatementId { get; set; }
        public int? InvoiceId { get; set; }
        public required string Type { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? DispatchNote { get; set; }
        public required string Material { get; set; }
        public string Unit { get; set; } = "m3";
        public decimal Quantity { get; set; }
        public decimal? Km { get; set; }
        public decimal PricePerM3 { get; set; }
        public decimal? TripValue { get; set; }
    }
}
