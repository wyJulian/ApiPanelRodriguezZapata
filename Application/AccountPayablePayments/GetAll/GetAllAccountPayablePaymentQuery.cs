using Domain.AccountPayablePayments;
using MediatR;

namespace Application.AccountPayablePayments.GetAll
{
    public class GetAllAccountPayablePaymentQuery : IRequest<List<AccountPayablePaymentDTO>>
    {
        public int? AccountPayableId { get; set; }
    }
}
