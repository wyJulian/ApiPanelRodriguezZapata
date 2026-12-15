using Domain.Expenses;
using FluentValidation;
using MediatR;

namespace Application.Expenses.Create
{
    public class CreateExpenseHandler : IRequestHandler<CreateExpenseCommand, ExpenseDTO>
    {
        private readonly IExpenseRepository _repository;
        private readonly IValidator<CreateExpenseCommand> _validator;

        public CreateExpenseHandler(IExpenseRepository repository, IValidator<CreateExpenseCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<ExpenseDTO> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Expense
            {
                Date = request.Date,
                TruckId = request.TruckId,
                Category = request.Category,
                Description = request.Description,
                Supplier = request.Supplier,
                ReceiptNumber = request.ReceiptNumber,
                PaymentMethod = request.PaymentMethod,
                Subtotal = request.Subtotal,
                Tax = request.Tax,
                Withholding = request.Withholding,
                CreditNote = request.CreditNote,
                Amount = request.Amount,
                WorksiteId = request.WorksiteId,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddExpenseAsync(entity);
            return new ExpenseDTO
            {
                Id = created.Id,
                Date = created.Date,
                TruckId = created.TruckId,
                Category = created.Category,
                Description = created.Description,
                Supplier = created.Supplier,
                ReceiptNumber = created.ReceiptNumber,
                PaymentMethod = created.PaymentMethod,
                Subtotal = created.Subtotal,
                Tax = created.Tax,
                Withholding = created.Withholding,
                CreditNote = created.CreditNote,
                Amount = created.Amount,
                WorksiteId = created.WorksiteId,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
