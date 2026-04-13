using Ardalis.Result;
using Contatos.Dominio.ObjetosDeValor;
using MediatR;

namespace Clientes.Aplicacao.Commands.CreateContato
{
    public class CreateContatoCommand : IRequest<Result<CreateContatoResponse>>
    {
        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public Sexo Sexo { get; set; }
    }
}
