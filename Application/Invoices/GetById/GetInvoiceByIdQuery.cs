using Domain.Invoices;
using MediatR;

namespace Application.Invoices.GetById
{
    public class GetInvoiceByIdQuery : IRequest<InvoiceDTO?>
    {
        public int Id { get; set; }
    }
}
