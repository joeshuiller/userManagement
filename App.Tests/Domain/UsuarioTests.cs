using Xunit;
using FluentAssertions;
using App.Domain.Entities;

namespace App.Tests.Domain;

public class UsuarioTests
{
    [Fact]
    public void Crear_DeberiaCrearUsuario_CuandoDatosSonValidos()
    {
        var usuario = Usuario.Crear("Juan", "juan@test.com");
        
        usuario.Should().NotBeNull();
        usuario.Nombre.Should().Be("Juan");
        usuario.Email.Should().Be("juan@test.com");
        usuario.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Crear_DeberiaLanzarExcepcion_CuandoNombreEsInvalido(string? nombreInvalido)
    {
        Action act = () => Usuario.Crear(nombreInvalido!, "test@test.com");

        act.Should().Throw<ArgumentException>()
           .WithMessage("El nombre es requerido.");
    }

    [Fact]
    public void Crear_DeberiaLanzarExcepcion_CuandoEmailEsInvalido()
    {
        Action act = () => Usuario.Crear("Juan", "emailinvalido.com");

        act.Should().Throw<ArgumentException>()
           .WithMessage("Email inválido.");
    }
}
