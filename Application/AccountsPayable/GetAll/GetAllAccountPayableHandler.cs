using Domain.AccountPayablePayments;
using Domain.AccountsPayable;
using MediatR;

namespace Application.AccountsPayable.GetAll
{
    public class GetAllAccountPayableHandler : IRequestHandler<GetAllAccountPayableQuery, List<AccountPayableDTO>>
    {
        private readonly IAccountPayableRepository _repository;
        private readonly IAccountPayablePaymentRepository _paymentRepository;

        public GetAllAccountPayableHandler(IAccountPayableRepository repository, IAccountPayablePaymentRepository paymentRepository)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;
        }

        public async Task<List<AccountPayableDTO>> Handle(GetAllAccountPayableQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAccountPayablesAsync(request.TruckId, request.ExpenseId, request.WorksiteId);
            var paid = (await _paymentRepository.GetAllAccountPayablePaymentsAsync())
                .GroupBy(p => p.AccountPayableId)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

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
                PaidAmount = paid.TryGetValue(x.Id, out var sum) ? sum : (x.Status == "paid" ? x.Amount : 0m),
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
