using Domain.Trucks;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.TruckScheduledMaintenances;

namespace Application.Trucks.Create
{
    public class CreateTruckHandler : IRequestHandler<CreateTruckCommand, TruckDTO>
    {
        private static readonly string[] DefaultActivities =
        {
            "Cambio aceite motor y filtro",
            "Engrase general (chasis y volco)",
            "Revisión frenos y ajuste",
            "Aceite caja / diferenciales",
            "Aceite y filtro hidráulico (volco)",
            "Rotación / alineación llantas"
        };

        private readonly ITruckRepository _repository;
        private readonly ITruckScheduledMaintenanceRepository _scheduledMaintenanceRepository;
        private readonly IValidator<CreateTruckCommand> _validator;

        public CreateTruckHandler(ITruckRepository repository, ITruckScheduledMaintenanceRepository scheduledMaintenanceRepository, IValidator<CreateTruckCommand> validator)
        {
            _repository = repository;
            _scheduledMaintenanceRepository = scheduledMaintenanceRepository;
            _validator = validator;
        }

        public async Task<TruckDTO> Handle(CreateTruckCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Truck
            {
                LicensePlate = request.LicensePlate,
                BedCapacityM3 = request.BedCapacityM3,
                IsActive = request.IsActive,
                Brand = request.Brand,
                Line = request.Line,
                Model = request.Model,
                Color = request.Color,
                ServiceType = request.ServiceType,
                FuelType = request.FuelType,
                Axles = request.Axles,
                PayloadTons = request.PayloadTons,
                Engine = request.Engine,
                Chassis = request.Chassis,
                SerialNumber = request.SerialNumber,
                EngineDisplacement = request.EngineDisplacement,
                TransitLicense = request.TransitLicense,
                Gps = request.Gps,
                Owner = request.Owner,
                OwnerIdNumber = request.OwnerIdNumber,
                AffiliatedCompany = request.AffiliatedCompany,
                OwnerPhone = request.OwnerPhone,
                CurrentKm = request.CurrentKm,
                TiresCheckedDate = request.TiresCheckedDate,
                DriverName = request.DriverName,
                DriverIdNumber = request.DriverIdNumber,
                DriverLicense = request.DriverLicense,
                DriverLicenseCategory = request.DriverLicenseCategory,
                DriverPhone = request.DriverPhone,
                DriverEmergencyContact = request.DriverEmergencyContact,
                CreatedDate = DateTime.UtcNow
            };

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var created = await _repository.AddTruckAsync(entity);
            foreach (var activity in DefaultActivities)
            {
                await _scheduledMaintenanceRepository.AddTruckScheduledMaintenanceAsync(new TruckScheduledMaintenance { TruckId = created.Id, Activity = activity, CreatedDate = DateTime.UtcNow });
            }

            scope.Complete();

            return new TruckDTO
            {
                Id = created.Id,
                LicensePlate = created.LicensePlate,
                BedCapacityM3 = created.BedCapacityM3,
                IsActive = created.IsActive,
                Brand = created.Brand,
                Line = created.Line,
                Model = created.Model,
                Color = created.Color,
                ServiceType = created.ServiceType,
                FuelType = created.FuelType,
                Axles = created.Axles,
                PayloadTons = created.PayloadTons,
                Engine = created.Engine,
                Chassis = created.Chassis,
                SerialNumber = created.SerialNumber,
                EngineDisplacement = created.EngineDisplacement,
                TransitLicense = created.TransitLicense,
                Gps = created.Gps,
                Owner = created.Owner,
                OwnerIdNumber = created.OwnerIdNumber,
                AffiliatedCompany = created.AffiliatedCompany,
                OwnerPhone = created.OwnerPhone,
                CurrentKm = created.CurrentKm,
                TiresCheckedDate = created.TiresCheckedDate,
                DriverName = created.DriverName,
                DriverIdNumber = created.DriverIdNumber,
                DriverLicense = created.DriverLicense,
                DriverLicenseCategory = created.DriverLicenseCategory,
                DriverPhone = created.DriverPhone,
                DriverEmergencyContact = created.DriverEmergencyContact,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
