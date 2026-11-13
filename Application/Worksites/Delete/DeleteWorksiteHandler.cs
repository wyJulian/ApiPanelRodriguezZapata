using Domain.Worksites;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.WorksitePrices;

namespace Application.Worksites.Delete
{
    public class DeleteWorksiteHandler : IRequestHandler<DeleteWorksiteCommand, bool>
    {
        private readonly IWorksiteRepository _repository;
        private readonly IValidator<DeleteWorksiteCommand> _validator;
        private readonly IWorksitePriceRepository _worksitePriceRepository;

        public DeleteWorksiteHandler(IWorksiteRepository repository, IValidator<DeleteWorksiteCommand> validator, IWorksitePriceRepository worksitePriceRepository)
        {
            _repository = repository;
            _validator = validator;
            _worksitePriceRepository = worksitePriceRepository;
        }

        public async Task<bool> Handle(DeleteWorksiteCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetWorksiteByIdAsync(request.Id) == null)
            {
                return false;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _worksitePriceRepository.DeleteByWorksiteIdAsync(request.Id);
            var deleted = await _repository.DeleteWorksiteAsync(request.Id);
            scope.Complete();
            return deleted;
        }
    }
}
