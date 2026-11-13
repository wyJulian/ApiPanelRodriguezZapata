namespace Domain.Reports
{
    public class AmountByTruck
    {
        public int? TruckId { get; set; }
        public decimal Amount { get; set; }
        public int Count { get; set; }
        public decimal Volume { get; set; }
    }
}
