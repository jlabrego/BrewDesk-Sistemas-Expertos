using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BrewDesk.Application;

public static class DependencyInjection 
{
    public static IServiceCollection AddApplication(this IServiceCollection services) 
    {
        // Escanea y registra automáticamente todos los validadores que existan en esta capa (FluentValidation)
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        
        return services;
    }
}