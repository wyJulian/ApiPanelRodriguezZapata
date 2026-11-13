using Domain.MonthlyOperations;
using MediatR;

namespace Application.MonthlyOperations.GetAll
{
    public class GetAllMonthlyOperationQuery : IRequest<List<MonthlyOperationDTO>>
    {
        public int? TruckId { get; set; }
    }
}
