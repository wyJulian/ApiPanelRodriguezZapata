using Domain.Expenses;
using FluentValidation;
using MediatR;

namespace Application.Expenses.GetById
{
    public class GetExpenseByIdHandler : IRequestHandler<GetExpenseByIdQuery, ExpenseDTO?>
    {
        private readonly IExpenseRepository _repository;
        private readonly IValidator<GetExpenseByIdQuery> _validator;

        public GetExpenseByIdHandler(IExpenseRepository repository, IValidator<GetExpenseByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<ExpenseDTO?> Handle(GetExpenseByIdQuery request, CancellationToken cancellationToken)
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

            return new ExpenseDTO
            {
                Id = entity.Id,
                Date = entity.Date,
                TruckId = entity.TruckId,
                Category = entity.Category,
                Description = entity.Description,
                Supplier = entity.Supplier,
                ReceiptNumber = entity.ReceiptNumber,
                PaymentMethod = entity.PaymentMethod,
                Subtotal = entity.Subtotal,
                Tax = entity.Tax,
                Withholding = entity.Withholding,
                CreditNote = entity.CreditNote,
                Amount = entity.Amount,
                WorksiteId = entity.WorksiteId,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
