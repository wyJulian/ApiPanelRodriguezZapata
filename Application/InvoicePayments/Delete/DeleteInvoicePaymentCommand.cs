using MediatR;

namespace Application.InvoicePayments.Delete
{
    public class DeleteInvoicePaymentCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
