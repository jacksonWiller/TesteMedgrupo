using Ardalis.Result;
using MediatR;

namespace Clientes.Aplicacao.Commands.UpdateContato
{
    public class UpdateContatoCommand : IRequest<Result<UpdateContatoResponse>>
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Sexo { get; set; }
    }
}
