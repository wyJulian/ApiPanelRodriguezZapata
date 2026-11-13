using Domain.Trips;
using FluentValidation;
using MediatR;

namespace Application.Trips.Create
{
    public class CreateTripHandler : IRequestHandler<CreateTripCommand, TripDTO>
    {
        private readonly ITripRepository _repository;
        private readonly IValidator<CreateTripCommand> _validator;

        public CreateTripHandler(ITripRepository repository, IValidator<CreateTripCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TripDTO> Handle(CreateTripCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Trip
            {
                Date = request.Date,
                TruckId = request.TruckId,
                ClientId = request.ClientId,
                WorksiteId = request.WorksiteId,
                BillingStatementId = request.BillingStatementId,
                InvoiceId = request.InvoiceId,
                Type = request.Type,
                ReceiptNumber = request.ReceiptNumber,
                DispatchNote = request.DispatchNote,
                Material = request.Material,
                VolumeM3 = request.VolumeM3,
                PricePerM3 = request.PricePerM3,
                IsManualPrice = request.IsManualPrice,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddTripAsync(entity);
            return new TripDTO
            {
                Id = created.Id,
                Date = created.Date,
                TruckId = created.TruckId,
                ClientId = created.ClientId,
                WorksiteId = created.WorksiteId,
                BillingStatementId = created.BillingStatementId,
                InvoiceId = created.InvoiceId,
                Type = created.Type,
                ReceiptNumber = created.ReceiptNumber,
                DispatchNote = created.DispatchNote,
                Material = created.Material,
                VolumeM3 = created.VolumeM3,
                PricePerM3 = created.PricePerM3,
                IsManualPrice = created.IsManualPrice,
                Total = created.Total,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
