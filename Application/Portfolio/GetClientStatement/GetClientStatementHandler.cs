using Domain.Reports;
using FluentValidation;
using MediatR;

namespace Application.Portfolio.GetClientStatement
{
    public class GetClientStatementHandler : IRequestHandler<GetClientStatementQuery, ClientStatementDetailDTO?>
    {
        private readonly ClientStatementBuilder _builder;
        private readonly IValidator<GetClientStatementQuery> _validator;

        public GetClientStatementHandler(ClientStatementBuilder builder, IValidator<GetClientStatementQuery> validator)
        {
            _builder = builder;
            _validator = validator;
        }

        public async Task<ClientStatementDetailDTO?> Handle(GetClientStatementQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            return (await _builder.BuildAsync(request.Id)).FirstOrDefault();
        }
    }
}
