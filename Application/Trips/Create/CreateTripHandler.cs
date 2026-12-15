using Domain.Trips;
using FluentValidation;
using MediatR;

namespace Application.Trips.Create
{
    public class CreateTripHandler : IRequestHandler<CreateTripCommand, TripDTO>
    {
        private readonly ITripRepository _repository;
        private readonly ITripCalculator _calculator;
        private readonly IValidator<CreateTripCommand> _validator;

        public CreateTripHandler(ITripRepository repository, ITripCalculator calculator, IValidator<CreateTripCommand> validator)
        {
            _repository = repository;
            _calculator = calculator;
            _validator = validator;
        }

        public async Task<TripDTO> Handle(CreateTripCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var calculation = await _calculator.CalculateAsync(request.WorksiteId!.Value, request.Material, request.Unit, request.Quantity, request.Km, request.PricePerM3, request.TripValue);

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
                Unit = request.Unit,
                Quantity = request.Quantity,
                Km = request.Km,
                VolumeM3 = calculation.VolumeM3,
                PricePerM3 = calculation.PricePerM3,
                TripValue = calculation.TripValue,
                IsManualPrice = calculation.IsManualPrice,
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
                Unit = created.Unit,
                Quantity = created.Quantity,
                Km = created.Km,
                VolumeM3 = created.VolumeM3,
                PricePerM3 = created.PricePerM3,
                TripValue = created.TripValue,
                IsManualPrice = created.IsManualPrice,
                Total = created.Total,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
