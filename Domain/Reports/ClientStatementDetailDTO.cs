namespace Domain.Reports
{
    public class ClientStatementDetailDTO : ClientStatementDTO
    {
        public string? TaxId { get; set; }
        public required List<ClientStatementWorksiteDTO> Worksites { get; set; }
        public required List<ClientStatementRelationDTO> Statements { get; set; }
        public required List<ClientStatementInvoiceDTO> Invoices { get; set; }
    }
}
