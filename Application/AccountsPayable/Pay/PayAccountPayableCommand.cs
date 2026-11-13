using Domain.AccountsPayable;
using MediatR;

namespace Application.AccountsPayable.Pay
{
    public class PayAccountPayableCommand : IRequest<AccountPayableDTO?>
    {
        public int Id { get; set; }
        public DateOnly PaidDate { get; set; }
        public decimal? Amount { get; set; }
    }
}
