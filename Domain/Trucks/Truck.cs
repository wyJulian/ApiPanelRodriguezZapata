namespace Domain.Trucks
{
    public class Truck
    {
        public int Id { get; set; }
        public required string LicensePlate { get; set; }
        public decimal BedCapacityM3 { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Brand { get; set; }
        public string? Line { get; set; }
        public string? Model { get; set; }
        public string? Color { get; set; }
        public string? ServiceType { get; set; }
        public string? FuelType { get; set; }
        public string? Axles { get; set; }
        public decimal? PayloadTons { get; set; }
        public string? Engine { get; set; }
        public string? Chassis { get; set; }
        public string? SerialNumber { get; set; }
        public string? EngineDisplacement { get; set; }
        public string? TransitLicense { get; set; }
        public string? Gps { get; set; }
        public string? Owner { get; set; }
        public string? OwnerIdNumber { get; set; }
        public string? AffiliatedCompany { get; set; }
        public string? OwnerPhone { get; set; }
        public int? CurrentKm { get; set; }
        public DateOnly? TiresCheckedDate { get; set; }
        public string? DriverName { get; set; }
        public string? DriverIdNumber { get; set; }
        public string? DriverLicense { get; set; }
        public string? DriverLicenseCategory { get; set; }
        public string? DriverPhone { get; set; }
        public string? DriverEmergencyContact { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
