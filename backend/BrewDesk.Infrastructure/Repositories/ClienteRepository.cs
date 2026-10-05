using Microsoft.EntityFrameworkCore;
using BrewDesk.Application.Interfaces;
using BrewDesk.Domain.Entities;
using BrewDesk.Infrastructure.Data;

namespace BrewDesk.Infrastructure.Repositories;

// Implementamos la interfaz (La finca obedece a la receta)
public class ClienteRepository : IClienteRepository {
    private readonly BrewDeskDBContext _context;
    
    // El constructor recibe el contexto de EF Core
    public ClienteRepository(BrewDeskDBContext context) {
        _context = context;
    }

    public async Task<IEnumerable<ClienteGlobal>> GetAllAsync() {
        return await _context.Globales.ToListAsync(); // Consulta real a BD 
    }
}
