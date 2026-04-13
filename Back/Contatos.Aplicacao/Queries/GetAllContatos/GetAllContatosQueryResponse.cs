using Clientes.Dominio.Dtos;

namespace Contatos.Aplicacao.Queries.GetAllContatos
{
    public class GetAllContatosQueryResponse
    {
        public List<ContatoDto> Contatos { get; set; }
        public int TotalRecords { get; set; }

        public GetAllContatosQueryResponse(List<ContatoDto> contatos, int totalRecords)
        {
            Contatos = contatos;
            TotalRecords = totalRecords;
        }
    }
}
