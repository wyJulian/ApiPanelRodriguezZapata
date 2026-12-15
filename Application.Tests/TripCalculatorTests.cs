using Application.Trips;
using Domain.Materials;
using Domain.Worksites;

namespace Application.Tests
{
    public class TripCalculatorTests
    {
        private static TripCalculator Build(Worksite worksite, params Material[] materials) =>
            new(new Worksites(worksite), new Materials(materials));

        private static Worksite MaterialWorksite() => new() { Id = 1, Name = "Obra", Status = "active", ChargeType = "material" };

        private static Worksite KmWorksite(decimal? tariff = 1250) => new() { Id = 1, Name = "Obra", Status = "active", ChargeType = "km", KmTariff = tariff };

        private static Worksite TripWorksite(decimal? price = 300000) => new() { Id = 1, Name = "Obra", Status = "active", ChargeType = "trip", TripPrice = price };

        private static Material Arena(decimal? density = 1.6m, decimal? price = 50000) => new() { Id = 1, WorksiteId = 1, Name = "Arena", DensityTonsPerM3 = density, PricePerM3 = price };

        [Fact]
        public async Task MaterialWorksiteUsesMaterialPriceInM3()
        {
            var result = await Build(MaterialWorksite(), Arena()).CalculateAsync(1, "Arena", "m3", 12, null, 0, null);

            Assert.Null(result.Error);
            Assert.Equal(12, result.VolumeM3);
            Assert.Equal(50000, result.PricePerM3);
            Assert.False(result.IsManualPrice);
        }

        [Fact]
        public async Task DifferentPriceIsMarkedManual()
        {
            var result = await Build(MaterialWorksite(), Arena()).CalculateAsync(1, "arena", "m3", 12, null, 60000, null);

            Assert.Equal(60000, result.PricePerM3);
            Assert.True(result.IsManualPrice);
        }

        [Fact]
        public async Task TonsAreConvertedWithDensity()
        {
            var result = await Build(MaterialWorksite(), Arena(1.6m)).CalculateAsync(1, "Arena", "ton", 8, null, 0, null);

            Assert.Equal(5, result.VolumeM3);
        }

        [Fact]
        public async Task TonsRoundHalfAwayFromZero()
        {
            var result = await Build(MaterialWorksite(), Arena(2m)).CalculateAsync(1, "Arena", "ton", 2.01m, null, 0, null);

            Assert.Equal(1.01m, result.VolumeM3);
        }

        [Fact]
        public async Task TonsWithoutDensityFail()
        {
            var result = await Build(MaterialWorksite(), Arena(null)).CalculateAsync(1, "Arena", "ton", 8, null, 0, null);

            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task MaterialWithoutPriceAndNoPriceGivenFails()
        {
            var result = await Build(MaterialWorksite(), Arena(price: null)).CalculateAsync(1, "Arena", "m3", 12, null, 0, null);

            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task MaterialOfAnotherWorksiteFails()
        {
            var result = await Build(MaterialWorksite(), Arena()).CalculateAsync(1, "Gravilla", "m3", 12, null, 0, null);

            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task ZeroVolumeFails()
        {
            var result = await Build(MaterialWorksite(), Arena()).CalculateAsync(1, "Arena", "m3", 0, null, 0, null);

            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task KmWorksiteMultipliesKmByTariff()
        {
            var result = await Build(KmWorksite(), Arena()).CalculateAsync(1, "Arena", "m3", 12, 76.3m, 0, null);

            Assert.Equal(95375, result.PricePerM3);
            Assert.False(result.IsManualPrice);
        }

        [Fact]
        public async Task KmWorksiteRowTariffOverridesAndIsManual()
        {
            var result = await Build(KmWorksite(), Arena()).CalculateAsync(1, "Arena", "m3", 12, 76.3m, 120000, null);

            Assert.Equal(120000, result.PricePerM3);
            Assert.True(result.IsManualPrice);
        }

        [Fact]
        public async Task KmWorksiteRequiresKm()
        {
            var calculator = Build(KmWorksite(), Arena());

            Assert.NotNull((await calculator.CalculateAsync(1, "Arena", "m3", 12, null, 0, null)).Error);
            Assert.NotNull((await calculator.CalculateAsync(1, "Arena", "m3", 12, 0, 0, null)).Error);
        }

        [Fact]
        public async Task KmWorksiteWithoutTariffFails()
        {
            var result = await Build(KmWorksite(null), Arena()).CalculateAsync(1, "Arena", "m3", 12, 50, 0, null);

            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task TripWorksiteUsesFixedPrice()
        {
            var result = await Build(TripWorksite(), Arena()).CalculateAsync(1, "Arena", "m3", 12, null, 0, null);

            Assert.Equal(300000, result.TripValue);
            Assert.False(result.IsManualPrice);
        }

        [Fact]
        public async Task TripWorksiteAcceptsAnotherValueAsManual()
        {
            var result = await Build(TripWorksite(), Arena()).CalculateAsync(1, "Arena", "m3", 12, null, 0, 350000);

            Assert.Equal(350000, result.TripValue);
            Assert.True(result.IsManualPrice);
        }

        [Fact]
        public async Task TripWorksiteWithoutAnyValueFails()
        {
            var result = await Build(TripWorksite(null), Arena()).CalculateAsync(1, "Arena", "m3", 12, null, 0, null);

            Assert.NotNull(result.Error);
        }

        private sealed class Worksites(Worksite worksite) : IWorksiteRepository
        {
            public Task<Worksite?> GetWorksiteByIdAsync(int id) => Task.FromResult<Worksite?>(id == worksite.Id ? worksite : null);
            public Task<List<Worksite>> GetAllWorksitesAsync(int? clientId = null) => throw new NotImplementedException();
            public Task<Worksite> AddWorksiteAsync(Worksite entity) => throw new NotImplementedException();
            public Task<Worksite> UpdateWorksiteAsync(Worksite entity) => throw new NotImplementedException();
            public Task<bool> DeleteWorksiteAsync(int id) => throw new NotImplementedException();
            public Task<int> CountByClientIdAsync(int id) => throw new NotImplementedException();
        }

        private sealed class Materials(Material[] items) : IMaterialRepository
        {
            public Task<List<Material>> GetAllMaterialsAsync(int? worksiteId = null) => Task.FromResult(items.Where(x => worksiteId == null || x.WorksiteId == worksiteId).ToList());
            public Task<Material?> GetMaterialByIdAsync(int id) => throw new NotImplementedException();
            public Task<Material> AddMaterialAsync(Material entity) => throw new NotImplementedException();
            public Task<Material> UpdateMaterialAsync(Material entity) => throw new NotImplementedException();
            public Task<bool> DeleteMaterialAsync(int id) => throw new NotImplementedException();
            public Task<bool> ExistsByWorksiteIdAndNameAsync(int worksiteId, string name, int? exceptId = null) => throw new NotImplementedException();
            public Task<int> DeleteByWorksiteIdAsync(int id) => throw new NotImplementedException();
        }
    }
}
