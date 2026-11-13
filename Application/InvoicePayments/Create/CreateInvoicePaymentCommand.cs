using Domain.Invoices;
using MediatR;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Create
{
    public class CreateInvoicePaymentCommand : IRequest<InvoicePaymentDTO>
    {
        public int InvoiceId { get; set; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public string? RecordedBy { get; set; }
    }
}
