using Microsoft.Data.SqlClient;
using Dapper;
using Xunit;
using FluentAssertions;
using App.Domain.Entities;
using App.Infrastructure.Repositories;

namespace App.Tests.Infrastructure;

// Prueba de integración directa con la Base de datos local (Docker Compose)
public class UsuarioRepositoryTests : IAsyncLifetime
{
    private readonly string _connectionString = "Server=localhost,1433;Database=GestionUsuariosDB;User Id=sa;Password=SuperSecretPass123!;TrustServerCertificate=True;";
    private readonly string _masterConnectionString = "Server=localhost,1433;Database=master;User Id=sa;Password=SuperSecretPass123!;TrustServerCertificate=True;";
    
    // Instancia del repositorio a probar
    private UsuarioRepository _repository = null!;

    // Usamos InitializeAsync (de IAsyncLifetime) en lugar del constructor
    // para manejar operaciones asíncronas de manera segura antes de las pruebas.
    public async Task InitializeAsync()
    {
        await EnsureDatabaseCreatedAsync();
        _repository = new UsuarioRepository(_connectionString);
    }

    public Task DisposeAsync()
    {
        // No necesitamos limpiar recursos complejos aquí
        return Task.CompletedTask;
    }

    private async Task EnsureDatabaseCreatedAsync()
    {
        try
        {
            using var connection = new SqlConnection(_masterConnectionString);
            await connection.OpenAsync();

            var dbExists = await connection.QueryFirstOrDefaultAsync<int>(
                "SELECT 1 FROM sys.databases WHERE name = 'GestionUsuariosDB'");
            
            if (dbExists == 0)
            {
                // Buscar el archivo init.sql hacia arriba en el árbol de directorios de forma segura
                var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
                while (directory != null && !File.Exists(Path.Combine(directory.FullName, "init.sql")))
                {
                    directory = directory.Parent;
                }

                if (directory == null)
                    throw new FileNotFoundException("No se encontró el archivo 'init.sql' en la estructura del proyecto.");

                var initSqlPath = Path.Combine(directory.FullName, "init.sql");
                var script = await File.ReadAllTextAsync(initSqlPath);
                
                // Dividir el archivo por 'GO' (separador de lotes de T-SQL)
                var commands = script.Split(new[] { "\r\nGO", "\nGO", "GO\r\n", "GO\n" }, StringSplitOptions.RemoveEmptyEntries);
                
                foreach (var cmd in commands)
                {
                    if (!string.IsNullOrWhiteSpace(cmd))
                        await connection.ExecuteAsync(cmd.Trim());
                }
            }
        }
        catch (SqlException ex)
        {
            // Fallar explícitamente si no hay conexión, para no ocultar el error real
            throw new Exception("No se pudo conectar a SQL Server local. ¿Aseguraste que Docker está corriendo?", ex);
        }
    }

    [Fact]
    public async Task IntegrationTest_FlujoCompletoDeBD()
    {
        // 1. Arrange & Add
        var guid = Guid.NewGuid().ToString().Substring(0, 8);
        var correo = $"test_{guid}@integration.com";
        
        // Asumiendo que el método Crear de tu Dominio hace sus validaciones correctas
        var usuarioParaCrear = Usuario.Crear("Integration Test", correo);

        // Act: Insertar
        var newId = await _repository.AddAsync(usuarioParaCrear);
        
        // Assert: Inserción
        newId.Should().BeGreaterThan(0, "El ID generado por Identity de la BD debe ser mayor a 0");

        // 2. Act & Assert: Traer todos
        var allUsers = await _repository.GetAllAsync();
        allUsers.Should().NotBeEmpty("Al menos debería existir el registro que acabamos de insertar");

        // 3. Act & Assert: Traer el específico
        var usuarioEnDb = await _repository.GetByIdAsync(newId);
        usuarioEnDb.Should().NotBeNull("El usuario recién creado debería encontrarse por su ID");
        usuarioEnDb!.Nombre.Should().Be("Integration Test");
        usuarioEnDb.Email.Should().Be(correo);
    }
}