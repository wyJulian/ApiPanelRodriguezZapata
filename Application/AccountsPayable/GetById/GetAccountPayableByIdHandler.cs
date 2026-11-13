using Domain.AccountPayablePayments;
using Domain.AccountsPayable;
using FluentValidation;
using MediatR;

namespace Application.AccountsPayable.GetById
{
    public class GetAccountPayableByIdHandler : IRequestHandler<GetAccountPayableByIdQuery, AccountPayableDTO?>
    {
        private readonly IAccountPayableRepository _repository;
        private readonly IAccountPayablePaymentRepository _paymentRepository;
        private readonly IValidator<GetAccountPayableByIdQuery> _validator;

        public GetAccountPayableByIdHandler(IAccountPayableRepository repository, IAccountPayablePaymentRepository paymentRepository, IValidator<GetAccountPayableByIdQuery> validator)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;
            _validator = validator;
        }

        public async Task<AccountPayableDTO?> Handle(GetAccountPayableByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetAccountPayableByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            var payments = await _paymentRepository.GetAllAccountPayablePaymentsAsync(entity.Id);

            return new AccountPayableDTO
            {
                Id = entity.Id,
                Date = entity.Date,
                TruckId = entity.TruckId,
                Category = entity.Category,
                Description = entity.Description,
                Supplier = entity.Supplier,
                SupplierInvoice = entity.SupplierInvoice,
                Amount = entity.Amount,
                PaidAmount = payments.Count > 0 ? payments.Sum(p => p.Amount) : (entity.Status == "paid" ? entity.Amount : 0m),
                TermDays = entity.TermDays,
                Status = entity.Status,
                PaidDate = entity.PaidDate,
                ExpenseId = entity.ExpenseId,
                WorksiteId = entity.WorksiteId,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
