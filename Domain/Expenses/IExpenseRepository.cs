namespace Domain.Expenses
{
    public interface IExpenseRepository
    {
        Task<List<Expense>> GetAllExpensesAsync(int? truckId = null, int? worksiteId = null);
        Task<Expense?> GetExpenseByIdAsync(int id);
        Task<Expense> AddExpenseAsync(Expense entity);
        Task<Expense> UpdateExpenseAsync(Expense entity);
        Task<bool> DeleteExpenseAsync(int id);
        Task<int> CountByTruckIdAsync(int id);
        Task<int> CountByWorksiteIdAsync(int id);
    }
}
