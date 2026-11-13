using Domain.Trucks;
using FluentValidation;
using MediatR;

namespace Application.Trucks.Update
{
    public class UpdateTruckHandler : IRequestHandler<UpdateTruckCommand, TruckDTO?>
    {
        private readonly ITruckRepository _repository;
        private readonly IValidator<UpdateTruckCommand> _validator;

        public UpdateTruckHandler(ITruckRepository repository, IValidator<UpdateTruckCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TruckDTO?> Handle(UpdateTruckCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetTruckByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.LicensePlate = request.LicensePlate;
            entity.BedCapacityM3 = request.BedCapacityM3;
            entity.IsActive = request.IsActive;
            entity.Brand = request.Brand;
            entity.Line = request.Line;
            entity.Model = request.Model;
            entity.Color = request.Color;
            entity.ServiceType = request.ServiceType;
            entity.FuelType = request.FuelType;
            entity.Axles = request.Axles;
            entity.PayloadTons = request.PayloadTons;
            entity.Engine = request.Engine;
            entity.Chassis = request.Chassis;
            entity.SerialNumber = request.SerialNumber;
            entity.EngineDisplacement = request.EngineDisplacement;
            entity.TransitLicense = request.TransitLicense;
            entity.Gps = request.Gps;
            entity.Owner = request.Owner;
            entity.OwnerIdNumber = request.OwnerIdNumber;
            entity.AffiliatedCompany = request.AffiliatedCompany;
            entity.OwnerPhone = request.OwnerPhone;
            entity.CurrentKm = request.CurrentKm;
            entity.TiresCheckedDate = request.TiresCheckedDate;
            entity.DriverName = request.DriverName;
            entity.DriverIdNumber = request.DriverIdNumber;
            entity.DriverLicense = request.DriverLicense;
            entity.DriverLicenseCategory = request.DriverLicenseCategory;
            entity.DriverPhone = request.DriverPhone;
            entity.DriverEmergencyContact = request.DriverEmergencyContact;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateTruckAsync(entity);
            return new TruckDTO
            {
                Id = updated.Id,
                LicensePlate = updated.LicensePlate,
                BedCapacityM3 = updated.BedCapacityM3,
                IsActive = updated.IsActive,
                Brand = updated.Brand,
                Line = updated.Line,
                Model = updated.Model,
                Color = updated.Color,
                ServiceType = updated.ServiceType,
                FuelType = updated.FuelType,
                Axles = updated.Axles,
                PayloadTons = updated.PayloadTons,
                Engine = updated.Engine,
                Chassis = updated.Chassis,
                SerialNumber = updated.SerialNumber,
                EngineDisplacement = updated.EngineDisplacement,
                TransitLicense = updated.TransitLicense,
                Gps = updated.Gps,
                Owner = updated.Owner,
                OwnerIdNumber = updated.OwnerIdNumber,
                AffiliatedCompany = updated.AffiliatedCompany,
                OwnerPhone = updated.OwnerPhone,
                CurrentKm = updated.CurrentKm,
                TiresCheckedDate = updated.TiresCheckedDate,
                DriverName = updated.DriverName,
                DriverIdNumber = updated.DriverIdNumber,
                DriverLicense = updated.DriverLicense,
                DriverLicenseCategory = updated.DriverLicenseCategory,
                DriverPhone = updated.DriverPhone,
                DriverEmergencyContact = updated.DriverEmergencyContact,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
