using Domain.Clients;
using FluentValidation;

namespace Application.Portfolio.ExportClientStatement
{
    public class ExportClientStatementValidator : AbstractValidator<ExportClientStatementQuery>
    {
        private readonly IClientRepository _clientRepository;

        public ExportClientStatementValidator(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;

            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("El código no es válido.");

            RuleFor(x => x.Id)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró el cliente (código {x.Id}).")
                .When(x => x.Id > 0);
        }
    }
}
