using Domain.Expenses;
using FluentValidation;
using MediatR;

namespace Application.Expenses.Update
{
    public class UpdateExpenseHandler : IRequestHandler<UpdateExpenseCommand, ExpenseDTO?>
    {
        private readonly IExpenseRepository _repository;
        private readonly IValidator<UpdateExpenseCommand> _validator;

        public UpdateExpenseHandler(IExpenseRepository repository, IValidator<UpdateExpenseCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<ExpenseDTO?> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetExpenseByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.Date = request.Date;
            entity.TruckId = request.TruckId;
            entity.Category = request.Category;
            entity.Description = request.Description;
            entity.Supplier = request.Supplier;
            entity.ReceiptNumber = request.ReceiptNumber;
            entity.PaymentMethod = request.PaymentMethod;
            entity.Subtotal = request.Subtotal;
            entity.Tax = request.Tax;
            entity.Withholding = request.Withholding;
            entity.CreditNote = request.CreditNote;
            entity.Amount = request.Amount;
            entity.WorksiteId = request.WorksiteId;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateExpenseAsync(entity);
            return new ExpenseDTO
            {
                Id = updated.Id,
                Date = updated.Date,
                TruckId = updated.TruckId,
                Category = updated.Category,
                Description = updated.Description,
                Supplier = updated.Supplier,
                ReceiptNumber = updated.ReceiptNumber,
                PaymentMethod = updated.PaymentMethod,
                Subtotal = updated.Subtotal,
                Tax = updated.Tax,
                Withholding = updated.Withholding,
                CreditNote = updated.CreditNote,
                Amount = updated.Amount,
                WorksiteId = updated.WorksiteId,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
