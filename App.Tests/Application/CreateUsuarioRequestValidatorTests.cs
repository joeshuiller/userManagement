using App.Application.DTOs;
using App.Application.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace App.Tests.Application;

public class CreateUsuarioRequestValidatorTests
{
    private readonly CreateUsuarioRequestValidator _validator = new();

    [Fact]
    public void Should_HaveError_When_NombreIsNull()
    {
        var model = new CreateUsuarioRequest(string.Empty, "test@test.com");
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Nombre)
              .WithErrorMessage("El nombre no puede estar vacío.");
    }

    [Fact]
    public void Should_HaveError_When_EmailIsInvalid()
    {
        var model = new CreateUsuarioRequest("Juan", "email-invalido");
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Email)
              .WithErrorMessage("El formato del correo electrónico no es válido.");
    }

    [Fact]
    public void Should_NotHaveError_When_RequestIsValid()
    {
        var model = new CreateUsuarioRequest("Juan Perez", "juan.perez@test.com");
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
