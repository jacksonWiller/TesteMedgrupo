using Ardalis.Result;
using MediatR;

namespace Clientes.Aplicacao.Commands.DeleteContato
{
    public class DeleteContatoCommand : IRequest<Result<DeleteContatoResponse>>
    {
        public Guid Id { get; set; }

        public DeleteContatoCommand(Guid id)
        {
            Id = id;
        }
    }
}
