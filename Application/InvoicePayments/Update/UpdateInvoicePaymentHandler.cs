using Domain.Invoices;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Update
{
    public class UpdateInvoicePaymentHandler : IRequestHandler<UpdateInvoicePaymentCommand, InvoicePaymentDTO?>
    {
        private readonly IInvoicePaymentRepository _repository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IValidator<UpdateInvoicePaymentCommand> _validator;

        public UpdateInvoicePaymentHandler(IInvoicePaymentRepository repository, IInvoiceRepository invoiceRepository, IValidator<UpdateInvoicePaymentCommand> validator)
        {
            _repository = repository;
            _invoiceRepository = invoiceRepository;
            _validator = validator;
        }

        public async Task<InvoicePaymentDTO?> Handle(UpdateInvoicePaymentCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetInvoicePaymentByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            entity.Date = request.Date;
            entity.Amount = request.Amount;
            entity.Note = request.Note;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateInvoicePaymentAsync(entity);

            var invoice = (await _invoiceRepository.GetInvoiceByIdAsync(entity.InvoiceId))!;
            var payments = await _repository.GetAllInvoicePaymentsAsync(entity.InvoiceId);
            var isPaid = payments.Count > 0 && payments.Sum(x => x.Amount) >= invoice.Amount;
            invoice.Status = isPaid ? "paid" : "pending";
            invoice.PaidDate = isPaid ? payments.Max(x => x.Date) : null;
            invoice.ModifiedDate = DateTime.UtcNow;
            await _invoiceRepository.UpdateInvoiceAsync(invoice);

            scope.Complete();
            return new InvoicePaymentDTO
            {
                Id = updated.Id,
                InvoiceId = updated.InvoiceId,
                Date = updated.Date,
                Amount = updated.Amount,
                Note = updated.Note,
                RecordedBy = updated.RecordedBy,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
