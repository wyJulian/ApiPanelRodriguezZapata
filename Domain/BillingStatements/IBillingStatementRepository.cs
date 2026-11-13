namespace Domain.BillingStatements
{
    public interface IBillingStatementRepository
    {
        Task<List<BillingStatement>> GetAllBillingStatementsAsync(int? clientId = null, int? invoiceId = null);
        Task<BillingStatement?> GetBillingStatementByIdAsync(int id);
        Task<BillingStatement> AddBillingStatementAsync(BillingStatement entity);
        Task<BillingStatement> UpdateBillingStatementAsync(BillingStatement entity);
        Task<bool> DeleteBillingStatementAsync(int id);
        Task<bool> ExistsByClientIdAndNumberAsync(int clientId, int number, int? exceptId = null);
        Task<int> CountByClientIdAsync(int id);
        Task<int> ClearByInvoiceIdAsync(int id);
    }
}
