using Domain.AccountsPayable;
using MediatR;

namespace Application.AccountsPayable.GetAll
{
    public class GetAllAccountPayableHandler : IRequestHandler<GetAllAccountPayableQuery, List<AccountPayableDTO>>
    {
        private readonly IAccountPayableRepository _repository;

        public GetAllAccountPayableHandler(IAccountPayableRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AccountPayableDTO>> Handle(GetAllAccountPayableQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAccountPayablesAsync(request.TruckId, request.ExpenseId, request.WorksiteId);
            return items.Select(x => new AccountPayableDTO
            {
                Id = x.Id,
                Date = x.Date,
                TruckId = x.TruckId,
                Category = x.Category,
                Description = x.Description,
                Supplier = x.Supplier,
                SupplierInvoice = x.SupplierInvoice,
                Amount = x.Amount,
                TermDays = x.TermDays,
                Status = x.Status,
                PaidDate = x.PaidDate,
                ExpenseId = x.ExpenseId,
                WorksiteId = x.WorksiteId,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
