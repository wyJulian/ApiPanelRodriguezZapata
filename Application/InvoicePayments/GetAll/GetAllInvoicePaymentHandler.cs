using Domain.Invoices;
using MediatR;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.GetAll
{
    public class GetAllInvoicePaymentHandler : IRequestHandler<GetAllInvoicePaymentQuery, List<InvoicePaymentDTO>>
    {
        private readonly IInvoicePaymentRepository _repository;

        public GetAllInvoicePaymentHandler(IInvoicePaymentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<InvoicePaymentDTO>> Handle(GetAllInvoicePaymentQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllInvoicePaymentsAsync(request.InvoiceId);
            return items.Select(x => new InvoicePaymentDTO
            {
                Id = x.Id,
                InvoiceId = x.InvoiceId,
                Date = x.Date,
                Amount = x.Amount,
                Note = x.Note,
                RecordedBy = x.RecordedBy,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
