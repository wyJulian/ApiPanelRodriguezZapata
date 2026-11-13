using Domain.Invoices;
using MediatR;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Update
{
    public class UpdateInvoicePaymentCommand : IRequest<InvoicePaymentDTO?>
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public string? RecordedBy { get; set; }
    }
}
