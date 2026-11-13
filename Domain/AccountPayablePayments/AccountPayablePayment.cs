namespace Domain.AccountPayablePayments
{
    public class AccountPayablePayment
    {
        public int Id { get; set; }
        public int AccountPayableId { get; set; }
        public int ExpenseId { get; set; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
