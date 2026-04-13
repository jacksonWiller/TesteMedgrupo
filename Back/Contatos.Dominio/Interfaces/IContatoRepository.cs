using Clientes.Dominio.Dtos;
using Clientes.Dominio.Entidades;

namespace Clientes.Dominio.Interfaces
{
    public interface IContatoRepository
    {
        Task<(List<ContatoDto>, int)> GetAllContatosAsync(
            string filter = null, string order = null, int pageNumber = 1, int pageSize = 10);
        Task<Contato> GetContatoByIdAsync(Guid contatoId);
        Task<Contato[]> GetContatosByNomeAsync(string nome);
        Task AdicionarAsync(Contato contato);
        Task AtualizarAsync(Contato contato);
    }
}
