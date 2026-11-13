using MediatR;

namespace Application.Invoices.Delete
{
    public class DeleteInvoiceCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
