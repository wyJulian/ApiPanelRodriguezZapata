namespace Domain.Reports
{
    public class AlertsDTO
    {
        public int Total { get; set; }
        public required List<InvoiceAlertDTO> Invoices { get; set; }
        public required List<PayableAlertDTO> Payables { get; set; }
        public required List<DocumentAlertDTO> Documents { get; set; }
        public required List<MaintenanceAlertDTO> Maintenance { get; set; }
    }
}
