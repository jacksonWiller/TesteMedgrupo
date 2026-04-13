using Ardalis.Result;
using MediatR;

namespace Clientes.Aplicacao.Queries.GetContatoById
{
    public class GetContatoByIdQuery : IRequest<Result<GetContatoByIdQueryResponse>>
    {
        public Guid Id { get; set; }

        public GetContatoByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
