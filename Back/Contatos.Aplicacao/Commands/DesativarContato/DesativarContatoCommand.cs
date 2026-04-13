using Ardalis.Result;
using MediatR;

namespace Clientes.Aplicacao.Commands.DesativarContato
{
    public class DesativarContatoCommand : IRequest<Result<DesativarContatoResponse>>
    {
        public Guid Id { get; set; }

        public DesativarContatoCommand(Guid id)
        {
            Id = id;
        }
    }
}
