namespace Clientes.Aplicacao.Commands.DeleteContato
{
    public class DeleteContatoResponse
    {
        public Guid Id { get; set; }

        public DeleteContatoResponse(Guid id)
        {
            Id = id;
        }
    }
}
