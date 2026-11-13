using Domain.MonthlyOperations;
using FluentValidation;
using MediatR;

namespace Application.MonthlyOperations.Delete
{
    public class DeleteMonthlyOperationHandler : IRequestHandler<DeleteMonthlyOperationCommand, bool>
    {
        private readonly IMonthlyOperationRepository _repository;
        private readonly IValidator<DeleteMonthlyOperationCommand> _validator;


        public DeleteMonthlyOperationHandler(IMonthlyOperationRepository repository, IValidator<DeleteMonthlyOperationCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteMonthlyOperationCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetMonthlyOperationByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteMonthlyOperationAsync(request.Id);
        }
    }
}
