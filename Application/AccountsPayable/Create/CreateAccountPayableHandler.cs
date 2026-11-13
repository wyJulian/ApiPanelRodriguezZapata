using Domain.AccountsPayable;
using FluentValidation;
using MediatR;

namespace Application.AccountsPayable.Create
{
    public class CreateAccountPayableHandler : IRequestHandler<CreateAccountPayableCommand, AccountPayableDTO>
    {
        private readonly IAccountPayableRepository _repository;
        private readonly IValidator<CreateAccountPayableCommand> _validator;

        public CreateAccountPayableHandler(IAccountPayableRepository repository, IValidator<CreateAccountPayableCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<AccountPayableDTO> Handle(CreateAccountPayableCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new AccountPayable
            {
                Date = request.Date,
                TruckId = request.TruckId,
                Category = request.Category,
                Description = request.Description,
                Supplier = request.Supplier,
                SupplierInvoice = request.SupplierInvoice,
                Amount = request.Amount,
                TermDays = request.TermDays,
                Status = request.Status,
                PaidDate = request.PaidDate,
                ExpenseId = request.ExpenseId,
                WorksiteId = request.WorksiteId,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddAccountPayableAsync(entity);
            return new AccountPayableDTO
            {
                Id = created.Id,
                Date = created.Date,
                TruckId = created.TruckId,
                Category = created.Category,
                Description = created.Description,
                Supplier = created.Supplier,
                SupplierInvoice = created.SupplierInvoice,
                Amount = created.Amount,
                TermDays = created.TermDays,
                Status = created.Status,
                PaidDate = created.PaidDate,
                ExpenseId = created.ExpenseId,
                WorksiteId = created.WorksiteId,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
