using Microsoft.EntityFrameworkCore;
using BrewDesk.Domain.Entities;

namespace BrewDesk.Infrastructure.Data;

public class BrewDeskDbContext : DbContext
{
    public BrewDeskDbContext(DbContextOptions<BrewDeskDbContext> options) : base(options) { }
    
    public DbSet<Cliente> Clientes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(c => c.IdCliente);
        });
    }
}