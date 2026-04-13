namespace Clientes.Aplicacao.Commands.UpdateContato
{
    public class UpdateContatoResponse
    {
        public Guid Id { get; set; }

        public UpdateContatoResponse(Guid id)
        {
            Id = id;
        }
    }
}
