using Microsoft.EntityFrameworkCore;
using BrewDesk.Domain.Entities;
using BrewDesk.Application.Interfaces;
using BrewDesk.Infrastructure.Data;

namespace BrewDesk.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly BrewDeskDbContext _context;

    public ClienteRepository(BrewDeskDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cliente>> GetAllAsync()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<Cliente?> GetByIdAsync(int id)
    {
        return await _context.Clientes.FindAsync(id);
    }

    public async Task<Cliente> AddAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
        
        // SaveChangesAsync envuelve la operación en una transacción SQL (COMMIT)
        await _context.SaveChangesAsync(); 
        
        return cliente;
    }
}