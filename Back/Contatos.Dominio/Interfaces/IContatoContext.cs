using Microsoft.EntityFrameworkCore;

namespace Clientes.Dominio.Interfaces
{
    public interface IContatoContext
    {
        DbSet<TEntity> Set<TEntity>() where TEntity : class;
    }
}
