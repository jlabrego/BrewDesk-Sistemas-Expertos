using BrewDesk.Domain.Entities;

namespace BrewDesk.Application.Interfaces;

public interface IClienteRepository {
    Task<IEnumerable<Cliente>> GetAllAsync();
    Task<Cliente> AddAsync(Cliente cliente);
}