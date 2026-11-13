using Domain.RolePermissions;
using Domain.Roles;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.Roles.Delete
{
    public class DeleteRoleHandler : IRequestHandler<DeleteRoleCommand, bool>
    {
        private readonly IRoleRepository _repository;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IValidator<DeleteRoleCommand> _validator;

        public DeleteRoleHandler(IRoleRepository repository, IRolePermissionRepository rolePermissionRepository, IValidator<DeleteRoleCommand> validator)
        {
            _repository = repository;
            _rolePermissionRepository = rolePermissionRepository;
            _validator = validator;
        }

        public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetRoleByIdAsync(request.Id) == null)
            {
                return false;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _rolePermissionRepository.DeleteByRoleIdAsync(request.Id);
            var deleted = await _repository.DeleteRoleAsync(request.Id);
            scope.Complete();
            return deleted;
        }
    }
}
