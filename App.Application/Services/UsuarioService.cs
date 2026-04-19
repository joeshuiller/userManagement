using App.Application.DTOs;
using App.Domain.Repositories;
using App.Domain.Entities;

namespace App.Application.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _repository;

    public UsuarioService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<UsuarioDto>> GetUsuariosAsync()
    {
        var usuarios = await _repository.GetAllAsync();
        return usuarios.Select(u => new UsuarioDto(u.Id, u.Nombre, u.Email, u.FechaCreacion));
    }

    public async Task<UsuarioDto?> GetUsuarioByIdAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);
        if (usuario == null) return null;
        
        return new UsuarioDto(usuario.Id, usuario.Nombre, usuario.Email, usuario.FechaCreacion);
    }

    public async Task<int> CrearUsuarioAsync(CreateUsuarioRequest request)
    {
        // El Dominio valida sus propias reglas
        var nuevoUsuario = Usuario.Crear(request.Nombre, request.Email);
        return await _repository.AddAsync(nuevoUsuario);
    }
}