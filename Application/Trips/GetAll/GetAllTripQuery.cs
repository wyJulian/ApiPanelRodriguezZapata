using Domain.Trips;
using MediatR;

namespace Application.Trips.GetAll
{
    public class GetAllTripQuery : IRequest<List<TripDTO>>
    {
        public int? TruckId { get; set; }
        public int? ClientId { get; set; }
        public int? WorksiteId { get; set; }
        public int? BillingStatementId { get; set; }
        public int? InvoiceId { get; set; }
    }
}
