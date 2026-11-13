using Domain.Reports;
using MediatR;

namespace Application.Dashboard.Get
{
    public class GetDashboardQuery : IRequest<DashboardDTO>
    {
        public string? Month { get; set; }
    }
}
