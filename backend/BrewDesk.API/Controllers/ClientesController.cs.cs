using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using BrewDesk.Application.Interfaces;
using BrewDesk.Domain.Entities;
using BrewDesk.Application.Features.Clientes.DTOs;

namespace BrewDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase 
{
    private readonly IClienteRepository _repository;
    private readonly IValidator<CreateClienteRequestDto> _validator;

    public ClientesController(IClienteRepository repository, IValidator<CreateClienteRequestDto> validator) 
    {
        _repository = repository;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> GetClientes() 
    {
        var clientes = await _repository.GetAllAsync();
        
        // Mapeo Manual: Entidad -> DTO de Salida
        var response = clientes.Select(c => new ClienteResponseDto 
        {
            IdCliente = c.IdCliente,
            Nombre = c.Nombre,
            Telefono = c.Telefono,
            Direccion = c.Direccion
        });

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CrearCliente([FromBody] CreateClienteRequestDto request) 
    {
        // 1. Ejecutar FluentValidation
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid) 
        {
            return BadRequest(validationResult.Errors); // HTTP 400 automático con detalles de validación
        }

        // 2. Mapeo Manual: DTO de Entrada -> Entidad (Previene Over-posting)
        var nuevoCliente = new Cliente 
        {
            Nombre = request.Nombre,
            Telefono = request.Telefono,
            Direccion = request.Direccion
        };

        // 3. Persistencia mediante el Repositorio
        var clienteCreado = await _repository.AddAsync(nuevoCliente);
        
        // 4. Mapeo de Retorno a DTO de Salida
        var response = new ClienteResponseDto 
        {
            IdCliente = clienteCreado.IdCliente,
            Nombre = clienteCreado.Nombre,
            Telefono = clienteCreado.Telefono,
            Direccion = clienteCreado.Direccion
        };

        return CreatedAtAction(nameof(GetClientes), new { id = response.IdCliente }, response);
    }
}