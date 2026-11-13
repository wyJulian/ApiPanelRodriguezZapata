using Domain.Reports;
using MediatR;

namespace Application.Results.Get
{
    public class GetResultsQuery : IRequest<ResultsDTO>
    {
        public int? Year { get; set; }
        public string? Month { get; set; }
    }
}
