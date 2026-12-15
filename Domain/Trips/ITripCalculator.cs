namespace Domain.Trips
{
    public interface ITripCalculator
    {
        Task<TripCalculation> CalculateAsync(int worksiteId, string material, string unit, decimal quantity, decimal? km, decimal pricePerM3, decimal? tripValue);
    }

    public record TripCalculation(decimal VolumeM3, decimal PricePerM3, bool IsManualPrice, string? Error, decimal? TripValue = null);
}
