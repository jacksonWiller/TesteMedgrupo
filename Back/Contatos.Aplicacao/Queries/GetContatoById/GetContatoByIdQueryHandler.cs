using Ardalis.Result;
using Ardalis.Result.FluentValidation;
using Clientes.Dominio.Interfaces;
using FluentValidation;
using MediatR;

namespace Clientes.Aplicacao.Queries.GetContatoById
{
    public class GetContatoByIdQueryHandler : IRequestHandler<GetContatoByIdQuery, Result<GetContatoByIdQueryResponse>>
    {
        private readonly IValidator<GetContatoByIdQuery> _validator;
        private readonly IContatoRepository _contatoRepository;

        public GetContatoByIdQueryHandler(
            IValidator<GetContatoByIdQuery> validator,
            IContatoRepository contatoRepository)
        {
            _validator = validator;
            _contatoRepository = contatoRepository;
        }

        public async Task<Result<GetContatoByIdQueryResponse>> Handle(GetContatoByIdQuery query, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(query, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result<GetContatoByIdQueryResponse>.Invalid(validationResult.AsErrors());
            }

            var contato = await _contatoRepository.GetContatoByIdAsync(query.Id);
            if (contato == null || !contato.Ativo)
            {
                return Result<GetContatoByIdQueryResponse>.NotFound("Contato não encontrado ou está inativo.");
            }

            var response = new GetContatoByIdQueryResponse(
                contato.Id,
                contato.Nome,
                contato.DataNascimento,
                contato.Sexo.CompareTo("M") == 0 ? "Masculino" : "Feminino",
                contato.Idade,
                contato.Ativo);

            return Result<GetContatoByIdQueryResponse>.Success(response);
        }
    }
}
