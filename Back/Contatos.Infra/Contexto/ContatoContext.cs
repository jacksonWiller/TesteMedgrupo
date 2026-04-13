using Clientes.Dominio.Entidades;
using Clientes.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Contatos.Infra.Contexto;

public class ContatoContext(DbContextOptions<ContatoContext> dbOptions) : BaseDbContext<ContatoContext>(dbOptions), IContatoContext
{
    public DbSet<Contato> Contatos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Contato>(entity =>
        {
            entity.Property(c => c.Sexo)
                .HasConversion<string>();

            entity.Ignore(c => c.Idade);
        });
    }
}
