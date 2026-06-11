using aula_11_06.Models;
using Microsoft.EntityFrameworkCore;

namespace aula_11_06.Context;

public class AgendaContext : DbContext
{
    public AgendaContext(DbContextOptions<AgendaContext> options)
        : base(options) { }

    public DbSet<Contato> Contatos { get; set; }
}
