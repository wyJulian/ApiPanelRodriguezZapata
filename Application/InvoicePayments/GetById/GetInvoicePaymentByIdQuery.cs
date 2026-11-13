using Domain.Invoices;
using MediatR;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.GetById
{
    public class GetInvoicePaymentByIdQuery : IRequest<InvoicePaymentDTO?>
    {
        public int Id { get; set; }
    }
}
