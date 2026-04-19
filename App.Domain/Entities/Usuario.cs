namespace App.Domain.Entities;

public class Usuario
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public string Email { get; private set; }
    public DateTime FechaCreacion { get; private set; }

    // Constructor privado para EF/Dapper
    private Usuario() { }

    // Factory method para creación
    public static Usuario Crear(string nombre, string email)
    {
        if (string.IsNullOrWhiteSpace(nombre)) 
            throw new ArgumentException("El nombre es requerido.");
        if (!email.Contains("@")) 
            throw new ArgumentException("Email inválido.");

        return new Usuario
        {
            Nombre = nombre,
            Email = email,
            FechaCreacion = DateTime.UtcNow // Regla de negocio: fecha actual UTC
        };
    }

    // Setters internos para cuando la BD hidrata el objeto
    public void SetId(int id) => Id = id;
}