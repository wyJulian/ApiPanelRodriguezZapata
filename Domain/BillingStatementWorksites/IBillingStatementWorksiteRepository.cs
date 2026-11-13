namespace Domain.BillingStatementWorksites
{
    public interface IBillingStatementWorksiteRepository
    {
        Task<List<BillingStatementWorksite>> GetAllBillingStatementWorksitesAsync(int? billingStatementId = null, int? worksiteId = null);
        Task<BillingStatementWorksite?> GetBillingStatementWorksiteByIdAsync(int id);
        Task<BillingStatementWorksite> AddBillingStatementWorksiteAsync(BillingStatementWorksite entity);
        Task<BillingStatementWorksite> UpdateBillingStatementWorksiteAsync(BillingStatementWorksite entity);
        Task<bool> DeleteBillingStatementWorksiteAsync(int id);
        Task<int> DeleteByBillingStatementIdAsync(int id);
        Task<int> CountByWorksiteIdAsync(int id);
    }
}
