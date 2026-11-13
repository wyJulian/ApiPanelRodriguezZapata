using Domain.Pages;
using FluentValidation;
using MediatR;

namespace Application.Pages.Delete
{
    public class DeletePageHandler : IRequestHandler<DeletePageCommand, bool>
    {
        private readonly IPageRepository _repository;
        private readonly IValidator<DeletePageCommand> _validator;

        public DeletePageHandler(IPageRepository repository, IValidator<DeletePageCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<bool> Handle(DeletePageCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetPageByIdAsync(request.Id) == null)
            {
                return false;
            }

            return await _repository.DeletePageAsync(request.Id);
        }
    }
}
