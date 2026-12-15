using Domain.Expenses;
using MediatR;

namespace Application.Expenses.GetAll
{
    public class GetAllExpenseHandler : IRequestHandler<GetAllExpenseQuery, List<ExpenseDTO>>
    {
        private readonly IExpenseRepository _repository;

        public GetAllExpenseHandler(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ExpenseDTO>> Handle(GetAllExpenseQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllExpensesAsync(request.TruckId, request.WorksiteId);
            return items.Select(x => new ExpenseDTO
            {
                Id = x.Id,
                Date = x.Date,
                TruckId = x.TruckId,
                Category = x.Category,
                Description = x.Description,
                Supplier = x.Supplier,
                ReceiptNumber = x.ReceiptNumber,
                PaymentMethod = x.PaymentMethod,
                Subtotal = x.Subtotal,
                Tax = x.Tax,
                Withholding = x.Withholding,
                CreditNote = x.CreditNote,
                Amount = x.Amount,
                WorksiteId = x.WorksiteId,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
