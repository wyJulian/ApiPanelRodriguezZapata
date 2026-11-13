using MediatR;

namespace Application.Worksites.Delete
{
    public class DeleteWorksiteCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
