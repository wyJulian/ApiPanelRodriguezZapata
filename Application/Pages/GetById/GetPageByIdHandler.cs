using Domain.Pages;
using FluentValidation;
using MediatR;

namespace Application.Pages.GetById
{
    public class GetPageByIdHandler : IRequestHandler<GetPageByIdQuery, PageDTO?>
    {
        private readonly IPageRepository _repository;
        private readonly IValidator<GetPageByIdQuery> _validator;

        public GetPageByIdHandler(IPageRepository repository, IValidator<GetPageByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<PageDTO?> Handle(GetPageByIdQuery request, CancellationToken cancellationToken)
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

            return new PageDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Route = entity.Route,
                Description = entity.Description,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
