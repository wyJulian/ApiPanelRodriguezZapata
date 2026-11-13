using Domain.Trips;
using MediatR;

namespace Application.Trips.GetAll
{
    public class GetAllTripHandler : IRequestHandler<GetAllTripQuery, List<TripDTO>>
    {
        private readonly ITripRepository _repository;

        public GetAllTripHandler(ITripRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TripDTO>> Handle(GetAllTripQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllTripsAsync(request.TruckId, request.ClientId, request.WorksiteId, request.BillingStatementId, request.InvoiceId);
            return items.Select(x => new TripDTO
            {
                Id = x.Id,
                Date = x.Date,
                TruckId = x.TruckId,
                ClientId = x.ClientId,
                WorksiteId = x.WorksiteId,
                BillingStatementId = x.BillingStatementId,
                InvoiceId = x.InvoiceId,
                Type = x.Type,
                ReceiptNumber = x.ReceiptNumber,
                DispatchNote = x.DispatchNote,
                Material = x.Material,
                VolumeM3 = x.VolumeM3,
                PricePerM3 = x.PricePerM3,
                IsManualPrice = x.IsManualPrice,
                Total = x.Total,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
