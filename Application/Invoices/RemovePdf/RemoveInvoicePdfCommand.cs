using MediatR;

namespace Application.Invoices.RemovePdf
{
    public class RemoveInvoicePdfCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
