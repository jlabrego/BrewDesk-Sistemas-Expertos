using DotNetEnv;
using BrewDesk.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Cargar variables de entorno desde el archivo .env local
Env.Load();

// 1. Obtener la cadena de conexión desde las variables de entorno
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__PostgresConnection") 
                       ?? throw new InvalidOperationException("Falta la cadena de conexión.");

// 2. Registrar servicios antes de builder.Build()
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddApplication();

// Inyección de infraestructura (Base de datos PostgreSQL y repositorios de BrewDesk)
builder.Services.AddInfrastructure(connectionString);

// 3. Construir la aplicación (una sola vez)
var app = builder.Build();

// 4. Configurar el pipeline HTTP y la documentación moderna con Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();