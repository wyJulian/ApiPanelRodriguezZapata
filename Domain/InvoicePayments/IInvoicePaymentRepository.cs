namespace Domain.InvoicePayments
{
    public interface IInvoicePaymentRepository
    {
        Task<List<InvoicePayment>> GetAllInvoicePaymentsAsync(int? invoiceId = null);
        Task<InvoicePayment?> GetInvoicePaymentByIdAsync(int id);
        Task<InvoicePayment> AddInvoicePaymentAsync(InvoicePayment entity);
        Task<InvoicePayment> UpdateInvoicePaymentAsync(InvoicePayment entity);
        Task<bool> DeleteInvoicePaymentAsync(int id);
        Task<int> DeleteByInvoiceIdAsync(int id);
    }
}
