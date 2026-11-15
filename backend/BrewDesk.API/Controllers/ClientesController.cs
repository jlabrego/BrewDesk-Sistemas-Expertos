using Microsoft.AspNetCore.Mvc;
using BrewDesk.Application.Interfaces;
using BrewDesk.Domain.Entities;

namespace BrewDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")] // Ruta resultante: http://localhost:puerto/api/clientes
public class ClientesController : ControllerBase 
{
    private readonly IClienteRepository _repository;

    // Inyección de Dependencias del Repositorio de Clientes
    public ClientesController(IClienteRepository repository) 
    {
        _repository = repository; 
    }

    // VERBO GET: Listar todos los clientes
    [HttpGet]
    public async Task<IActionResult> GetClientes() 
    {
        var clientes = await _repository.GetAllAsync();
        return Ok(clientes); // HTTP 200 OK
    }

    // VERBO POST: Registrar un nuevo cliente
    [HttpPost]
    public async Task<IActionResult> CrearCliente([FromBody] Cliente cliente) 
    {
        if (string.IsNullOrWhiteSpace(cliente.Nombre)) 
        {
            return BadRequest("El nombre del cliente es obligatorio."); // HTTP 400 Bad Request
        }

        var nuevoCliente = await _repository.AddAsync(cliente);
        
        // HTTP 201 Created: Devuelve la respuesta RESTful apuntando al listado
        return CreatedAtAction(nameof(GetClientes), new { id = nuevoCliente.IdCliente }, nuevoCliente);
    }
}