using MediatR;

namespace Application.Companies.Delete
{
    public class DeleteCompanyCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
