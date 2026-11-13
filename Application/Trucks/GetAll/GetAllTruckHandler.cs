using Domain.Trucks;
using MediatR;

namespace Application.Trucks.GetAll
{
    public class GetAllTruckHandler : IRequestHandler<GetAllTruckQuery, List<TruckDTO>>
    {
        private readonly ITruckRepository _repository;

        public GetAllTruckHandler(ITruckRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TruckDTO>> Handle(GetAllTruckQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllTrucksAsync();
            return items.Select(x => new TruckDTO
            {
                Id = x.Id,
                LicensePlate = x.LicensePlate,
                BedCapacityM3 = x.BedCapacityM3,
                IsActive = x.IsActive,
                Brand = x.Brand,
                Line = x.Line,
                Model = x.Model,
                Color = x.Color,
                ServiceType = x.ServiceType,
                FuelType = x.FuelType,
                Axles = x.Axles,
                PayloadTons = x.PayloadTons,
                Engine = x.Engine,
                Chassis = x.Chassis,
                SerialNumber = x.SerialNumber,
                EngineDisplacement = x.EngineDisplacement,
                TransitLicense = x.TransitLicense,
                Gps = x.Gps,
                Owner = x.Owner,
                OwnerIdNumber = x.OwnerIdNumber,
                AffiliatedCompany = x.AffiliatedCompany,
                OwnerPhone = x.OwnerPhone,
                CurrentKm = x.CurrentKm,
                TiresCheckedDate = x.TiresCheckedDate,
                DriverName = x.DriverName,
                DriverIdNumber = x.DriverIdNumber,
                DriverLicense = x.DriverLicense,
                DriverLicenseCategory = x.DriverLicenseCategory,
                DriverPhone = x.DriverPhone,
                DriverEmergencyContact = x.DriverEmergencyContact,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
