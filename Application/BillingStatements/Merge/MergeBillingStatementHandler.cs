using Application.IServices;
using Domain.BillingStatements;
using Domain.BillingStatementWorksites;
using Domain.Trips;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.BillingStatements.Merge
{
    public class MergeBillingStatementHandler : IRequestHandler<MergeBillingStatementCommand, BillingStatementDTO?>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementWorksiteRepository _billingStatementWorksiteRepository;
        private readonly IPdfStorage _pdfStorage;
        private readonly IValidator<MergeBillingStatementCommand> _validator;

        public MergeBillingStatementHandler(IBillingStatementRepository repository, ITripRepository tripRepository, IBillingStatementWorksiteRepository billingStatementWorksiteRepository, IPdfStorage pdfStorage, IValidator<MergeBillingStatementCommand> validator)
        {
            _repository = repository;
            _tripRepository = tripRepository;
            _billingStatementWorksiteRepository = billingStatementWorksiteRepository;
            _pdfStorage = pdfStorage;
            _validator = validator;
        }

        public async Task<BillingStatementDTO?> Handle(MergeBillingStatementCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var target = await _repository.GetBillingStatementByIdAsync(request.TargetId);
            if (target == null)
            {
                return null;
            }

            var removedPdfs = new List<string>();

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach (var sourceId in request.SourceIds)
            {
                var source = (await _repository.GetBillingStatementByIdAsync(sourceId))!;

                foreach (var trip in await _tripRepository.GetAllTripsAsync(billingStatementId: sourceId))
                {
                    var tracked = (await _tripRepository.GetTripByIdAsync(trip.Id))!;
                    tracked.BillingStatementId = target.Id;
                    tracked.ModifiedDate = DateTime.UtcNow;
                    await _tripRepository.UpdateTripAsync(tracked);
                }

                await _billingStatementWorksiteRepository.DeleteByBillingStatementIdAsync(sourceId);
                await _repository.DeleteBillingStatementAsync(sourceId);

                if (source.PdfPath != null)
                {
                    removedPdfs.Add(source.PdfPath);
                }
            }

            await _billingStatementWorksiteRepository.DeleteByBillingStatementIdAsync(target.Id);
            var merged = await _tripRepository.GetAllTripsAsync(billingStatementId: target.Id);
            foreach (var worksiteId in merged.Where(x => x.WorksiteId.HasValue).Select(x => x.WorksiteId!.Value).Distinct())
            {
                await _billingStatementWorksiteRepository.AddBillingStatementWorksiteAsync(new BillingStatementWorksite
                {
                    BillingStatementId = target.Id,
                    WorksiteId = worksiteId,
                    CreatedDate = DateTime.UtcNow
                });
            }

            target.ModifiedDate = DateTime.UtcNow;
            var updated = await _repository.UpdateBillingStatementAsync(target);

            scope.Complete();

            foreach (var path in removedPdfs)
            {
                _pdfStorage.Delete(path);
            }

            return new BillingStatementDTO
            {
                Id = updated.Id,
                Number = updated.Number,
                ClientId = updated.ClientId,
                Date = updated.Date,
                InvoiceId = updated.InvoiceId,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate,
                HasPdf = updated.PdfPath != null,
                PdfName = updated.PdfName
            };
        }
    }
}
