using Domain.Invoices;
using MediatR;

namespace Application.Invoices.Issue
{
    public class IssueInvoiceCommand : IRequest<InvoiceDTO>
    {
        public required string Number { get; set; }
        public int ClientId { get; set; }
        public DateOnly IssueDate { get; set; }
        public List<int> BillingStatementIds { get; set; } = new();
        public List<int> TripIds { get; set; } = new();
    }
}
