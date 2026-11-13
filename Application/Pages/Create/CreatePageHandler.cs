using Domain.Pages;
using FluentValidation;
using MediatR;

namespace Application.Pages.Create
{
    public class CreatePageHandler : IRequestHandler<CreatePageCommand, PageDTO>
    {
        private readonly IPageRepository _repository;
        private readonly IValidator<CreatePageCommand> _validator;

        public CreatePageHandler(IPageRepository repository, IValidator<CreatePageCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<PageDTO> Handle(CreatePageCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var created = await _repository.AddPageAsync(new Page
            {
                Name = request.Name.Trim(),
                Route = request.Route,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                CreatedDate = DateTime.UtcNow
            });
            return new PageDTO
            {
                Id = created.Id,
                Name = created.Name,
                Route = created.Route,
                Description = created.Description,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
