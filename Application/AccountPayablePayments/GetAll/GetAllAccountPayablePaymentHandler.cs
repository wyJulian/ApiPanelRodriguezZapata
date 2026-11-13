using Domain.AccountPayablePayments;
using MediatR;

namespace Application.AccountPayablePayments.GetAll
{
    public class GetAllAccountPayablePaymentHandler : IRequestHandler<GetAllAccountPayablePaymentQuery, List<AccountPayablePaymentDTO>>
    {
        private readonly IAccountPayablePaymentRepository _repository;

        public GetAllAccountPayablePaymentHandler(IAccountPayablePaymentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AccountPayablePaymentDTO>> Handle(GetAllAccountPayablePaymentQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAccountPayablePaymentsAsync(request.AccountPayableId);
            return items.Select(x => new AccountPayablePaymentDTO
            {
                Id = x.Id,
                AccountPayableId = x.AccountPayableId,
                ExpenseId = x.ExpenseId,
                Date = x.Date,
                Amount = x.Amount,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
