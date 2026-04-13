namespace Clientes.Aplicacao.Commands.DesativarContato
{
    public class DesativarContatoResponse
    {
        public Guid Id { get; set; }

        public DesativarContatoResponse(Guid id)
        {
            Id = id;
        }
    }
}
