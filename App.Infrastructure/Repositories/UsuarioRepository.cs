using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using App.Domain.Entities;
using App.Domain.Repositories;

namespace App.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly string _connectionString;

    public UsuarioRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<Usuario>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<Usuario>(
            "sp_GetUsuarios", 
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Usuario?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<Usuario>(
            "sp_GetUsuarioById", 
            new { Id = id }, 
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> AddAsync(Usuario usuario)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var parameters = new DynamicParameters();
        parameters.Add("@Nombre", usuario.Nombre);
        parameters.Add("@Email", usuario.Email);
        parameters.Add("@FechaCreacion", usuario.FechaCreacion);
        parameters.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await connection.ExecuteAsync(
            "sp_CreateUsuario", 
            parameters, 
            commandType: CommandType.StoredProcedure);

        var newId = parameters.Get<int>("@NewId");
        usuario.SetId(newId); // Actualizamos la entidad con el ID generado
        
        return newId;
    }
}