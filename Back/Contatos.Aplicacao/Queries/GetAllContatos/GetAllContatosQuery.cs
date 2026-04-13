using Ardalis.Result;
using Contatos.Aplicacao.Queries.GetAllContatos;
using MediatR;

namespace Clientes.Aplicacao.Queries.GetAllContatos
{
    public class GetAllContatosQuery : IRequest<Result<GetAllContatosQueryResponse>>
    {
        public string? Filter { get; set; }
        public string? Order { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
