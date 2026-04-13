using Clientes.Dominio.Dtos;
using Clientes.Dominio.Entidades;
using Clientes.Dominio.Interfaces;
using Contatos.Infra.Contexto;
using Fop;
using Fop.FopExpression;
using Microsoft.EntityFrameworkCore;

namespace Clientes.Infra.Repositorios
{
    public class ContatoRepository : IContatoRepository
    {
        private readonly ContatoContext _dataContext;

        public ContatoRepository(ContatoContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<(List<ContatoDto>, int)> GetAllContatosAsync(
            string filter = null,
            string order = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            var fopRequest = FopExpressionBuilder<Contato>.Build(filter, order, pageNumber, pageSize);

            var (filteredContatos, totalRecords) = _dataContext.Contatos
                .Where(x => !x.Removido && x.Ativo)
                .AsNoTracking()
                .ApplyFop(fopRequest);

            var contatosLista = await filteredContatos.ToListAsync();

            var contatosListaDto = contatosLista?.Select(c => new ContatoDto
            {
                Id = c.Id,
                Nome = c.Nome,
                DataNascimento = c.DataNascimento,
                Sexo = c.Sexo.ToString(),
                Idade = c.Idade,
                Ativo = c.Ativo
            }).ToList();

            return (contatosListaDto, totalRecords);
        }

        public async Task<Contato[]> GetContatosByNomeAsync(string nome)
        {
            IQueryable<Contato> query = _dataContext.Contatos;

            query = query.AsNoTracking().OrderBy(c => c.Nome)
                        .Where(c => c.Nome.ToLower().Contains(nome.ToLower()) && !c.Removido && c.Ativo);

            return await query.ToArrayAsync();
        }

        public async Task<Contato> GetContatoByIdAsync(Guid contatoId)
        {
            return await _dataContext.Contatos
                .FirstOrDefaultAsync(c => c.Id == contatoId && !c.Removido);
        }

        public async Task AdicionarAsync(Contato contato)
        {
            await _dataContext.Contatos.AddAsync(contato);
            await _dataContext.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Contato contato)
        {
            _dataContext.Contatos.Update(contato);
            await _dataContext.SaveChangesAsync();
        }
    }
}
