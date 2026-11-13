using Domain.Invoices;
using MediatR;

namespace Application.Invoices.GetAll
{
    public class GetAllInvoiceQuery : IRequest<List<InvoiceDTO>>
    {
        public int? ClientId { get; set; }
    }
}
