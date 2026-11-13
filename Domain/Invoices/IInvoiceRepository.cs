namespace Domain.Invoices
{
    public interface IInvoiceRepository
    {
        Task<List<Invoice>> GetAllInvoicesAsync(int? clientId = null);
        Task<Invoice?> GetInvoiceByIdAsync(int id);
        Task<Invoice> AddInvoiceAsync(Invoice entity);
        Task<Invoice> UpdateInvoiceAsync(Invoice entity);
        Task<bool> DeleteInvoiceAsync(int id);
        Task<bool> ExistsByNumberAsync(string value, int? exceptId = null);
        Task<int> CountByClientIdAsync(int id);
    }
}
