using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.GetAll
{
    public class GetAllBillingStatementHandler : IRequestHandler<GetAllBillingStatementQuery, List<BillingStatementDTO>>
    {
        private readonly IBillingStatementRepository _repository;

        public GetAllBillingStatementHandler(IBillingStatementRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<BillingStatementDTO>> Handle(GetAllBillingStatementQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllBillingStatementsAsync(request.ClientId, request.InvoiceId);
            return items.Select(x => new BillingStatementDTO
            {
                Id = x.Id,
                Number = x.Number,
                ClientId = x.ClientId,
                Date = x.Date,
                FromDate = x.FromDate,
                ToDate = x.ToDate,
                InvoiceId = x.InvoiceId,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate,
                HasPdf = x.PdfPath != null,
                PdfName = x.PdfName
            }).ToList();
        }
    }
}
