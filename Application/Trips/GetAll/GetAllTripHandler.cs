using Domain.BillingStatements;
using Domain.Invoices;
using Domain.Trips;
using MediatR;

namespace Application.Trips.GetAll
{
    public class GetAllTripHandler : IRequestHandler<GetAllTripQuery, List<TripDTO>>
    {
        private readonly ITripRepository _repository;
        private readonly IBillingStatementRepository _statementRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public GetAllTripHandler(ITripRepository repository, IBillingStatementRepository statementRepository, IInvoiceRepository invoiceRepository)
        {
            _repository = repository;
            _statementRepository = statementRepository;
            _invoiceRepository = invoiceRepository;
        }

        public async Task<List<TripDTO>> Handle(GetAllTripQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllTripsAsync(request.TruckId, request.ClientId, request.WorksiteId, request.BillingStatementId, request.InvoiceId);
            var statementNumbers = items.Any(x => x.BillingStatementId.HasValue)
                ? (await _statementRepository.GetAllBillingStatementsAsync()).ToDictionary(s => s.Id, s => s.Number)
                : new Dictionary<int, int>();
            var invoiceNumbers = items.Any(x => x.InvoiceId.HasValue)
                ? (await _invoiceRepository.GetAllInvoicesAsync()).ToDictionary(i => i.Id, i => i.Number)
                : new Dictionary<int, string>();

            return items.Select(x => new TripDTO
            {
                Id = x.Id,
                Date = x.Date,
                TruckId = x.TruckId,
                ClientId = x.ClientId,
                WorksiteId = x.WorksiteId,
                BillingStatementId = x.BillingStatementId,
                InvoiceId = x.InvoiceId,
                BillingStatementNumber = x.BillingStatementId.HasValue && statementNumbers.TryGetValue(x.BillingStatementId.Value, out var statementNumber) ? statementNumber : null,
                InvoiceNumber = x.InvoiceId.HasValue && invoiceNumbers.TryGetValue(x.InvoiceId.Value, out var invoiceNumber) ? invoiceNumber : null,
                Type = x.Type,
                ReceiptNumber = x.ReceiptNumber,
                DispatchNote = x.DispatchNote,
                Material = x.Material,
                Unit = x.Unit,
                Quantity = x.Quantity,
                Km = x.Km,
                VolumeM3 = x.VolumeM3,
                PricePerM3 = x.PricePerM3,
                TripValue = x.TripValue,
                IsManualPrice = x.IsManualPrice,
                Total = x.Total,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
