using Domain.Materials;
using Domain.Trips;
using Domain.Worksites;

namespace Application.Trips
{
    public class TripCalculator : ITripCalculator
    {
        private readonly IWorksiteRepository _worksiteRepository;
        private readonly IMaterialRepository _materialRepository;

        public TripCalculator(IWorksiteRepository worksiteRepository, IMaterialRepository materialRepository)
        {
            _worksiteRepository = worksiteRepository;
            _materialRepository = materialRepository;
        }

        public async Task<TripCalculation> CalculateAsync(int worksiteId, string material, string unit, decimal quantity, decimal? km, decimal pricePerM3, decimal? tripValue)
        {
            var worksite = await _worksiteRepository.GetWorksiteByIdAsync(worksiteId);
            if (worksite == null)
            {
                return Fail($"No se encontró la obra (código {worksiteId}).");
            }

            var name = material.Trim();
            var found = (await _materialRepository.GetAllMaterialsAsync(worksiteId))
                .FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
            if (found == null)
            {
                return Fail($"El material '{name}' no es de esta obra.");
            }

            var volume = quantity;
            if (unit == "ton")
            {
                if (found.DensityTonsPerM3 is not > 0)
                {
                    return Fail($"El material '{found.Name}' no tiene densidad; se necesita para pasar toneladas a m³.");
                }

                volume = Math.Round(quantity / found.DensityTonsPerM3.Value, 2, MidpointRounding.AwayFromZero);
            }

            if (volume <= 0)
            {
                return Fail("El volumen en m³ debe ser mayor que cero.");
            }

            if (worksite.ChargeType == "trip")
            {
                var value = tripValue is > 0 ? tripValue : worksite.TripPrice;
                if (value is not > 0)
                {
                    return Fail("El valor del viaje es obligatorio: la obra no tiene valor por viaje.");
                }

                return new TripCalculation(volume, 0, value != worksite.TripPrice, null, value);
            }

            decimal? defaultPrice;
            if (worksite.ChargeType == "km")
            {
                if (km is not > 0)
                {
                    return Fail("Los km son obligatorios y deben ser mayores que cero en una obra que se cobra por km.");
                }

                if (worksite.KmTariff is not > 0)
                {
                    return Fail("La obra no tiene tarifa por km.");
                }

                defaultPrice = Math.Round(km.Value * worksite.KmTariff.Value, 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                defaultPrice = found.PricePerM3 is > 0 ? found.PricePerM3 : null;
            }

            var price = pricePerM3 > 0 ? pricePerM3 : defaultPrice ?? 0;
            if (price <= 0)
            {
                return Fail("El valor por m³ es obligatorio: el material no tiene valor.");
            }

            var manual = defaultPrice == null || Math.Abs(defaultPrice.Value - price) > 0.0001m;
            return new TripCalculation(volume, price, manual, null);
        }

        private static TripCalculation Fail(string error) => new(0, 0, false, error);
    }
}
