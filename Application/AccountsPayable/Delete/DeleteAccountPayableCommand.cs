using MediatR;

namespace Application.AccountsPayable.Delete
{
    public class DeleteAccountPayableCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
