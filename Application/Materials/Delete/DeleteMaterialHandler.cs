using Domain.Materials;
using FluentValidation;
using MediatR;

namespace Application.Materials.Delete
{
    public class DeleteMaterialHandler : IRequestHandler<DeleteMaterialCommand, bool>
    {
        private readonly IMaterialRepository _repository;
        private readonly IValidator<DeleteMaterialCommand> _validator;

        public DeleteMaterialHandler(IMaterialRepository repository, IValidator<DeleteMaterialCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<bool> Handle(DeleteMaterialCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetMaterialByIdAsync(request.Id) == null)
            {
                return false;
            }

            return await _repository.DeleteMaterialAsync(request.Id);
        }
    }
}
