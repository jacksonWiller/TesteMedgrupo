namespace Clientes.Aplicacao.Commands.CreateContato
{
    public class CreateContatoResponse
    {
        public Guid Id { get; set; }

        public CreateContatoResponse(Guid id)
        {
            Id = id;
        }
    }
}
