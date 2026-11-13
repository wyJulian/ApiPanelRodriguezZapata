namespace Domain.Reports
{
    public class ResultsDTO
    {
        public int Year { get; set; }
        public string? Period { get; set; }
        public required List<ResultMonthDTO> Months { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal TotalCollected { get; set; }
        public int TotalTrips { get; set; }
        public required List<ResultTruckDTO> Trucks { get; set; }
        public decimal GeneralExpense { get; set; }
        public required List<ResultCategoryDTO> Categories { get; set; }
    }
}
