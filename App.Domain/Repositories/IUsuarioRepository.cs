using App.Domain.Entities;
namespace App.Domain.Repositories;

public interface IUsuarioRepository
{
    Task<IEnumerable<Usuario>> GetAllAsync();
    Task<Usuario?> GetByIdAsync(int id);
    Task<int> AddAsync(Usuario usuario);
}