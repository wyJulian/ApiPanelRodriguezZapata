using Application.IServices;
using Domain.BillingStatements;
using Domain.Trips;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatements.Delete
{
    public class DeleteBillingStatementHandler : IRequestHandler<DeleteBillingStatementCommand, bool>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly IValidator<DeleteBillingStatementCommand> _validator;
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementWorksiteRepository _billingStatementWorksiteRepository;
        private readonly IPdfStorage _pdfStorage;

        public DeleteBillingStatementHandler(IBillingStatementRepository repository, IValidator<DeleteBillingStatementCommand> validator, ITripRepository tripRepository, IBillingStatementWorksiteRepository billingStatementWorksiteRepository, IPdfStorage pdfStorage)
        {
            _repository = repository;
            _validator = validator;
            _tripRepository = tripRepository;
            _billingStatementWorksiteRepository = billingStatementWorksiteRepository;
            _pdfStorage = pdfStorage;
        }

        public async Task<bool> Handle(DeleteBillingStatementCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var existing = await _repository.GetBillingStatementByIdAsync(request.Id);
            if (existing == null)
            {
                return false;
            }

            var pdfPath = existing.PdfPath;

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _tripRepository.DeleteByBillingStatementIdAsync(request.Id);
            await _billingStatementWorksiteRepository.DeleteByBillingStatementIdAsync(request.Id);
            var deleted = await _repository.DeleteBillingStatementAsync(request.Id);
            scope.Complete();

            if (deleted && pdfPath != null)
            {
                _pdfStorage.Delete(pdfPath);
            }

            return deleted;
        }
    }
}
