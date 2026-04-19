using App.Api.Middlewares;
using App.Application.Services;
using App.Domain.Repositories;
using App.Infrastructure.Repositories;
using App.Application.Validators;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 1. CONFIGURACIÓN DE BASE DE DATOS
// ============================================================
// Obtenemos la cadena de conexión de appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");


// ============================================================
// 2. INYECCIÓN DE DEPENDENCIAS (Clean Architecture)
// ============================================================
// Infraestructura: Registramos el repositorio inyectándole la cadena de conexión
builder.Services.AddScoped<IUsuarioRepository>(provider => new UsuarioRepository(connectionString));

// Aplicación: Registramos el caso de uso
builder.Services.AddScoped<UsuarioService>();

// Validaciones: Escaneamos el ensamblado para registrar todos los validadores automáticamente
builder.Services.AddValidatorsFromAssemblyContaining<CreateUsuarioRequestValidator>();


// ============================================================
// 3. CONFIGURACIÓN DE LA API Y MANEJO DE ERRORES GLOBALES
// ============================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// Agregamos soporte para estandarizar errores (ProblemDetails) y nuestro manejador
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", app =>
    {
        app.AllowAnyOrigin()  // Permite cualquier origen (localhost:3000, 4200, etc.)
           .AllowAnyHeader()  // Permite cualquier cabecera
           .AllowAnyMethod(); // Permite GET, POST, PUT, DELETE, etc.
    });
});

// ============================================================
// 4. CONSTRUCCIÓN Y PIPELINE (Middlewares)
// ============================================================
var app = builder.Build();

// Configuración para el entorno de desarrollo (Swagger)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

// ¡Importante! Activar el middleware que usa nuestro GlobalExceptionHandler
app.UseExceptionHandler(); 

// Solo forzar HTTPS si NO estamos en desarrollo
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthorization();
app.MapControllers();

app.Run();
