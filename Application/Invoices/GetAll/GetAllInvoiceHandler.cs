using Domain.Invoices;
using MediatR;

namespace Application.Invoices.GetAll
{
    public class GetAllInvoiceHandler : IRequestHandler<GetAllInvoiceQuery, List<InvoiceDTO>>
    {
        private readonly IInvoiceRepository _repository;

        public GetAllInvoiceHandler(IInvoiceRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<InvoiceDTO>> Handle(GetAllInvoiceQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllInvoicesAsync(request.ClientId);
            return items.Select(x => new InvoiceDTO
            {
                Id = x.Id,
                Number = x.Number,
                ClientId = x.ClientId,
                IssueDate = x.IssueDate,
                Amount = x.Amount,
                Status = x.Status,
                PaidDate = x.PaidDate,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate,
                HasPdf = x.PdfPath != null,
                PdfName = x.PdfName
            }).ToList();
        }
    }
}
