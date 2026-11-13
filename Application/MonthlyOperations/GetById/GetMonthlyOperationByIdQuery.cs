using Domain.MonthlyOperations;
using MediatR;

namespace Application.MonthlyOperations.GetById
{
    public class GetMonthlyOperationByIdQuery : IRequest<MonthlyOperationDTO?>
    {
        public int Id { get; set; }
    }
}
