using Microsoft.EntityFrameworkCore;
using BrewDesk.Domain.Entities;

namespace BrewDesk.Infrastructure.Data;

public class BrewDeskDbContext : DbContext {
    public BrewDeskDbContext(DbContextOptions<BrewDeskDbContext> options) : base(options) { }
    
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
}