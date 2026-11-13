using Domain.AccountsPayable;
using MediatR;

namespace Application.AccountsPayable.GetById
{
    public class GetAccountPayableByIdQuery : IRequest<AccountPayableDTO?>
    {
        public int Id { get; set; }
    }
}
