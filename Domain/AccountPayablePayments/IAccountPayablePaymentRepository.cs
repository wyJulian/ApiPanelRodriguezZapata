namespace Domain.AccountPayablePayments
{
    public interface IAccountPayablePaymentRepository
    {
        Task<List<AccountPayablePayment>> GetAllAccountPayablePaymentsAsync(int? accountPayableId = null, int? expenseId = null);
        Task<AccountPayablePayment> AddAccountPayablePaymentAsync(AccountPayablePayment entity);
        Task<decimal> SumByAccountPayableIdAsync(int id);
        Task<int> DeleteByAccountPayableIdAsync(int id);
        Task<int> DeleteByExpenseIdAsync(int id);
    }
}
