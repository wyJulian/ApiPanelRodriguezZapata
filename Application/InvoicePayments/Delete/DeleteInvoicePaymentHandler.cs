using Domain.Invoices;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Delete
{
    public class DeleteInvoicePaymentHandler : IRequestHandler<DeleteInvoicePaymentCommand, bool>
    {
        private readonly IInvoicePaymentRepository _repository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IValidator<DeleteInvoicePaymentCommand> _validator;


        public DeleteInvoicePaymentHandler(IInvoicePaymentRepository repository, IInvoiceRepository invoiceRepository, IValidator<DeleteInvoicePaymentCommand> validator)
        {
            _repository = repository;
            _invoiceRepository = invoiceRepository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteInvoicePaymentCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetInvoicePaymentByIdAsync(request.Id);
            if (entity == null)
            {
                return false;
            }


            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var deleted = await _repository.DeleteInvoicePaymentAsync(request.Id);

            var invoice = (await _invoiceRepository.GetInvoiceByIdAsync(entity.InvoiceId))!;
            var payments = await _repository.GetAllInvoicePaymentsAsync(entity.InvoiceId);
            var isPaid = payments.Count > 0 && payments.Sum(x => x.Amount) >= invoice.Amount;
            invoice.Status = isPaid ? "paid" : "pending";
            invoice.PaidDate = isPaid ? payments.Max(x => x.Date) : null;
            invoice.ModifiedDate = DateTime.UtcNow;
            await _invoiceRepository.UpdateInvoiceAsync(invoice);

            scope.Complete();
            return deleted;
        }
    }
}
