using Domain.Invoices;
using MediatR;

namespace Application.Invoices.GetPdf
{
    public class GetInvoicePdfQuery : IRequest<InvoicePdfDTO?>
    {
        public int Id { get; set; }
    }
}
