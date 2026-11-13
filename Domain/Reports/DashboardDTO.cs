namespace Domain.Reports
{
    public class DashboardDTO
    {
        public required string Month { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public decimal Profit { get; set; }
        public decimal PreviousIncome { get; set; }
        public decimal PreviousExpense { get; set; }
        public decimal PreviousProfit { get; set; }
        public int TripCount { get; set; }
        public decimal ReceivableTotal { get; set; }
        public int ReceivableInvoiceCount { get; set; }
        public int OverdueInvoiceCount { get; set; }
        public decimal PayableTotal { get; set; }
        public int PayableCount { get; set; }
        public required List<MonthSummaryDTO> LastMonths { get; set; }
        public required List<TruckSummaryDTO> Trucks { get; set; }
        public int Year { get; set; }
        public required List<ClientTotalDTO> TopClients { get; set; }
    }
}
