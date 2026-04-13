using Ardalis.Result;
using Ardalis.Result.FluentValidation;
using Clientes.Aplicacao.Queries.GetAllContatos;
using Clientes.Dominio.Interfaces;
using FluentValidation;
using MediatR;

namespace Contatos.Aplicacao.Queries.GetAllContatos
{
    public class GetAllContatosQueryHandler : IRequestHandler<GetAllContatosQuery, Result<GetAllContatosQueryResponse>>
    {
        private readonly IValidator<GetAllContatosQuery> _validator;
        private readonly IContatoRepository _contatoRepository;

        public GetAllContatosQueryHandler(
            IValidator<GetAllContatosQuery> validator,
            IContatoRepository contatoRepository)
        {
            _validator = validator;
            _contatoRepository = contatoRepository;
        }

        public async Task<Result<GetAllContatosQueryResponse>> Handle(GetAllContatosQuery query, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(query, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result.Invalid(validationResult.AsErrors());
            }

            var (contatos, totalRecords) = await _contatoRepository.GetAllContatosAsync(
                query.Filter,
                query.Order,
                query.PageNumber,
                query.PageSize);

            var response = new GetAllContatosQueryResponse(contatos, totalRecords);
            return Result<GetAllContatosQueryResponse>.Success(response);
        }
    }
}
