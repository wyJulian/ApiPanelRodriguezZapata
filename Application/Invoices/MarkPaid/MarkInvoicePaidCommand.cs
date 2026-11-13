using Domain.Invoices;
using MediatR;

namespace Application.Invoices.MarkPaid
{
    public class MarkInvoicePaidCommand : IRequest<InvoiceDTO>
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public string? RecordedBy { get; set; }
    }
}
