using Domain.BillingStatements;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.GetAll
{
    public class GetAllBillingStatementWorksiteHandler : IRequestHandler<GetAllBillingStatementWorksiteQuery, List<BillingStatementWorksiteDTO>>
    {
        private readonly IBillingStatementWorksiteRepository _repository;

        public GetAllBillingStatementWorksiteHandler(IBillingStatementWorksiteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<BillingStatementWorksiteDTO>> Handle(GetAllBillingStatementWorksiteQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllBillingStatementWorksitesAsync(request.BillingStatementId, request.WorksiteId);
            return items.Select(x => new BillingStatementWorksiteDTO
            {
                Id = x.Id,
                BillingStatementId = x.BillingStatementId,
                WorksiteId = x.WorksiteId,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
