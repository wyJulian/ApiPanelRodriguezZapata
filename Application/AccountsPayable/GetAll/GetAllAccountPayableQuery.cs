using Domain.AccountsPayable;
using MediatR;

namespace Application.AccountsPayable.GetAll
{
    public class GetAllAccountPayableQuery : IRequest<List<AccountPayableDTO>>
    {
        public int? TruckId { get; set; }
        public int? ExpenseId { get; set; }
        public int? WorksiteId { get; set; }
    }
}
