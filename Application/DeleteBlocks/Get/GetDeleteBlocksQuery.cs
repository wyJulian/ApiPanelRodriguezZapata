using Domain.Reports;
using MediatR;

namespace Application.DeleteBlocks.Get
{
    public class GetDeleteBlocksQuery : IRequest<List<DeleteBlockDTO>>
    {
        public required string Entity { get; set; }
    }
}
