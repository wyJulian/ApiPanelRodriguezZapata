using Domain.Clients;
using Domain.Worksites;
using FluentValidation;

namespace Application.Worksites.Update
{
    public class UpdateWorksiteValidator : AbstractValidator<UpdateWorksiteCommand>
    {
        private readonly IClientRepository _clientRepository;

        public UpdateWorksiteValidator(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Worksite ID must be greater than 0.");

            RuleFor(x => x.ClientId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _clientRepository.GetClientByIdAsync(id) != null)
                .WithMessage(x => $"The Client record {x.ClientId} does not exist.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Location)
                .MaximumLength(200);

            RuleFor(x => x.Contact)
                .MaximumLength(150);

            RuleFor(x => x.Phone)
                .MaximumLength(30);

            RuleFor(x => x.Email)
                .MaximumLength(150)
                .EmailAddress().WithMessage("The email is not valid.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.Status)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Status)
                .Must(v => new[] { "active", "finished" }.Contains(v))
                .WithMessage("Status must be one of: active, finished.");
        }
    }
}
