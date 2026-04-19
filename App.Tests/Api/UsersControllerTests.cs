using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using FluentValidation.Results;
using App.Api.Controllers;
using App.Application.Services;
using App.Domain.Repositories;
using App.Application.DTOs;
using App.Domain.Entities;

namespace App.Tests.Api;

public class UsersControllerTests
{
    private readonly Mock<IUsuarioRepository> _mockRepo;
    private readonly Mock<IValidator<CreateUsuarioRequest>> _mockValidator;
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _mockRepo = new Mock<IUsuarioRepository>();
        var service = new UsuarioService(_mockRepo.Object);
        _mockValidator = new Mock<IValidator<CreateUsuarioRequest>>();

        _controller = new UsersController(service, _mockValidator.Object);
    }

    [Fact]
    public async Task Obtener_DeberiaRetornarOk_CuandoUsuarioExiste()
    {
        int userId = 1;
        var usuario = Usuario.Crear("Juan", "juan@test.com");
        usuario.SetId(userId);
        
        _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(usuario);

        var result = await _controller.Obtener(userId);

        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        
        var dto = okResult.Value as UsuarioDto;
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(userId);
    }

    [Fact]
    public async Task Obtener_DeberiaRetornarNotFound_CuandoUsuarioNoExiste()
    {
        int userId = 99;
        _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((Usuario?)null);

        var result = await _controller.Obtener(userId);

        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
        notFoundResult.Value.Should().Be("Usuario no encontrado.");
    }

    [Fact]
    public async Task Crear_DeberiaLanzarValidationException_CuandoRequestEsInvalido()
    {
        var request = new CreateUsuarioRequest("", "invalido");
        var validationFailures = new List<ValidationFailure> { new ValidationFailure("Nombre", "Requerido") };
        
        _mockValidator.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(new ValidationResult(validationFailures));

        Func<Task> act = async () => await _controller.Crear(request);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task Crear_DeberiaRetornarCreatedAtAction_CuandoRequestEsValido()
    {
        var request = new CreateUsuarioRequest("Pedro", "pedro@test.com");
        
        _mockValidator.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(new ValidationResult());
        
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Usuario>())).ReturnsAsync(10);

        var result = await _controller.Crear(request);

        var createdResult = result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        createdResult!.StatusCode.Should().Be(201);
        createdResult.ActionName.Should().Be(nameof(_controller.Obtener));
        createdResult.RouteValues!["id"].Should().Be(10);
        createdResult.Value.Should().Be(10);
    }
}
