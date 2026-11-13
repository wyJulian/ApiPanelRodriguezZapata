using Application.IServices;
using Domain.BillingStatements;
using Domain.Invoices;
using Domain.Trips;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.InvoicePayments;

namespace Application.Invoices.Delete
{
    public class DeleteInvoiceHandler : IRequestHandler<DeleteInvoiceCommand, bool>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IValidator<DeleteInvoiceCommand> _validator;
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementRepository _billingStatementRepository;
        private readonly IInvoicePaymentRepository _invoicePaymentRepository;
        private readonly IPdfStorage _pdfStorage;

        public DeleteInvoiceHandler(IInvoiceRepository repository, IValidator<DeleteInvoiceCommand> validator, ITripRepository tripRepository, IBillingStatementRepository billingStatementRepository, IInvoicePaymentRepository invoicePaymentRepository, IPdfStorage pdfStorage)
        {
            _repository = repository;
            _validator = validator;
            _tripRepository = tripRepository;
            _billingStatementRepository = billingStatementRepository;
            _invoicePaymentRepository = invoicePaymentRepository;
            _pdfStorage = pdfStorage;
        }

        public async Task<bool> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var existing = await _repository.GetInvoiceByIdAsync(request.Id);
            if (existing == null)
            {
                return false;
            }

            var pdfPath = existing.PdfPath;

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _tripRepository.ClearByInvoiceIdAsync(request.Id);
            await _billingStatementRepository.ClearByInvoiceIdAsync(request.Id);
            await _invoicePaymentRepository.DeleteByInvoiceIdAsync(request.Id);
            var deleted = await _repository.DeleteInvoiceAsync(request.Id);
            scope.Complete();

            if (deleted && pdfPath != null)
            {
                _pdfStorage.Delete(pdfPath);
            }

            return deleted;
        }
    }
}
