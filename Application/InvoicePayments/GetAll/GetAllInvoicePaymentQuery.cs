using Domain.Invoices;
using MediatR;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.GetAll
{
    public class GetAllInvoicePaymentQuery : IRequest<List<InvoicePaymentDTO>>
    {
        public int? InvoiceId { get; set; }
    }
}
