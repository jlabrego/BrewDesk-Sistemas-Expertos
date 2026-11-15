using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BrewDesk.Application.Interfaces;
using BrewDesk.Infrastructure.Data;
using BrewDesk.Infrastructure.Repositories;

namespace BrewDesk.Infrastructure;

public static class DependencyInjection {
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString) {
        
        // 1. Configuramos el acceso a PostgreSQL
        services.AddDbContext<BrewDeskDbContext>(options =>
            options.UseNpgsql(connectionString));

        // 2. LA INYECCIÓN CLAVE (El contrato firmado por el Gerente):
        // "Cada vez que un Chef (Controlador) pida la Receta (IHabitoRepository), 
        // entrégale los datos de la Finca PostgreSQL (HabitoRepository)"
        services.AddScoped<IClienteRepository, ClienteRepository>();

        return services;
    }
}
