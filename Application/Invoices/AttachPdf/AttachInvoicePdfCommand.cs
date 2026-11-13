using Domain.Invoices;
using MediatR;

namespace Application.Invoices.AttachPdf
{
    public class AttachInvoicePdfCommand : IRequest<InvoiceDTO?>
    {
        public int Id { get; set; }
        public required string FileName { get; set; }
        public long Length { get; set; }
        public required Stream Content { get; set; }
    }
}
