using Xunit;
using Moq;
using FluentAssertions;
using App.Application.Services;
using App.Domain.Repositories;
using App.Domain.Entities;
using App.Application.DTOs;

namespace App.Tests.Application;

public class UsuarioServiceTests
{
    private readonly Mock<IUsuarioRepository> _mockRepo;
    private readonly UsuarioService _service;

    public UsuarioServiceTests()
    {
        _mockRepo = new Mock<IUsuarioRepository>();
        _service = new UsuarioService(_mockRepo.Object);
    }

    [Fact]
    public async Task GetUsuarioByIdAsync_DeberiaRetornarDto_CuandoExiste()
    {
        int userId = 1;
        var usuario = Usuario.Crear("Juan Perez", "juan@test.com");
        usuario.SetId(userId);
        
        _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(usuario);

        var result = await _service.GetUsuarioByIdAsync(userId);

        result.Should().NotBeNull();
        result!.Id.Should().Be(userId);
        result.Nombre.Should().Be("Juan Perez");
    }

    [Fact]
    public async Task GetUsuarioByIdAsync_DeberiaRetornarNull_CuandoNoExiste()
    {
        int userId = 99;
        _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((Usuario?)null);

        var result = await _service.GetUsuarioByIdAsync(userId);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CrearUsuarioAsync_DeberiaLlamarAlRepoYRetornarId()
    {
        var request = new CreateUsuarioRequest("Maria", "maria@test.com");
        int expectedId = 5;

        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Usuario>())).ReturnsAsync(expectedId);

        var result = await _service.CrearUsuarioAsync(request);

        result.Should().Be(expectedId);
        _mockRepo.Verify(r => r.AddAsync(It.Is<Usuario>(u => u.Nombre == "Maria" && u.Email == "maria@test.com")), Times.Once);
    }
    
    [Fact]
    public async Task GetUsuariosAsync_DeberiaRetornarListaDeUsuarioDto_CuandoExistenUsuarios()
    {
        // Arrange: Creamos entidades de Dominio simuladas
        var usuario1 = Usuario.Crear("Carlos", "carlos@test.com");
        usuario1.SetId(1);
        
        var usuario2 = Usuario.Crear("Ana", "ana@test.com");
        usuario2.SetId(2);

        var usuariosFake = new List<Usuario> { usuario1, usuario2 };

        // Le decimos al Mock del repositorio qué debe devolver cuando lo llamen
        _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(usuariosFake);

        // Act: Llamamos al método real de nuestro servicio
        var resultado = await _service.GetUsuariosAsync();

        // Assert: Verificamos que el mapeo a DTO se hizo correctamente
        resultado.Should().NotBeNull();
        resultado.Should().HaveCount(2);
        
        // Verificamos que los datos se transfirieron bien del Dominio al DTO
        var primerDto = resultado.First();
        primerDto.Id.Should().Be(1);
        primerDto.Nombre.Should().Be("Carlos");
        primerDto.Email.Should().Be("carlos@test.com");
        
        var segundoDto = resultado.Last();
        segundoDto.Id.Should().Be(2);
    }

    [Fact]
    public async Task GetUsuariosAsync_DeberiaRetornarListaVacia_CuandoNoHayUsuarios()
    {
        // Arrange: Simulamos que la base de datos está vacía
        _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<Usuario>());

        // Act
        var resultado = await _service.GetUsuariosAsync();

        // Assert: Verificamos que devuelva una lista vacía y no un error o nulo
        resultado.Should().NotBeNull();
        resultado.Should().BeEmpty();
    }
}
