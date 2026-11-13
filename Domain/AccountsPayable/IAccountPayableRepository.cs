namespace Domain.AccountsPayable
{
    public interface IAccountPayableRepository
    {
        Task<List<AccountPayable>> GetAllAccountPayablesAsync(int? truckId = null, int? expenseId = null, int? worksiteId = null);
        Task<AccountPayable?> GetAccountPayableByIdAsync(int id);
        Task<AccountPayable> AddAccountPayableAsync(AccountPayable entity);
        Task<AccountPayable> UpdateAccountPayableAsync(AccountPayable entity);
        Task<bool> DeleteAccountPayableAsync(int id);
        Task<int> CountByTruckIdAsync(int id);
        Task<int> ClearByExpenseIdAsync(int id);
        Task<int> CountByWorksiteIdAsync(int id);
    }
}
