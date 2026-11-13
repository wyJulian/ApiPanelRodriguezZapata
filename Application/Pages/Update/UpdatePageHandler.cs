using Domain.Pages;
using FluentValidation;
using MediatR;

namespace Application.Pages.Update
{
    public class UpdatePageHandler : IRequestHandler<UpdatePageCommand, PageDTO?>
    {
        private readonly IPageRepository _repository;
        private readonly IValidator<UpdatePageCommand> _validator;

        public UpdatePageHandler(IPageRepository repository, IValidator<UpdatePageCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<PageDTO?> Handle(UpdatePageCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetPageByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            entity.Name = request.Name.Trim();
            entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdatePageAsync(entity);
            return new PageDTO
            {
                Id = updated.Id,
                Name = updated.Name,
                Route = updated.Route,
                Description = updated.Description,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
