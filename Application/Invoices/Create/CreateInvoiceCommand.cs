using Domain.Invoices;
using MediatR;

namespace Application.Invoices.Create
{
    public class CreateInvoiceCommand : IRequest<InvoiceDTO>
    {
        public required string Number { get; set; }
        public int ClientId { get; set; }
        public DateOnly IssueDate { get; set; }
        public decimal Amount { get; set; }
        public required string Status { get; set; }
        public DateOnly? PaidDate { get; set; }
    }
}
