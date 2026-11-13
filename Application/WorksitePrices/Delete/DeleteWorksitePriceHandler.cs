using Domain.Worksites;
using FluentValidation;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.Delete
{
    public class DeleteWorksitePriceHandler : IRequestHandler<DeleteWorksitePriceCommand, bool>
    {
        private readonly IWorksitePriceRepository _repository;
        private readonly IValidator<DeleteWorksitePriceCommand> _validator;


        public DeleteWorksitePriceHandler(IWorksitePriceRepository repository, IValidator<DeleteWorksitePriceCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteWorksitePriceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetWorksitePriceByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteWorksitePriceAsync(request.Id);
        }
    }
}
