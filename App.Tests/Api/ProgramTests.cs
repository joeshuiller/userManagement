using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace App.Tests.Api;

public class ProgramTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProgramTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetApiUsers_ShouldReturnSuccess()
    {
        var client = _factory.CreateClient();

        // Ya que borraste /weatherforecast, probaremos el endpoint real de tu controlador
        var response = await client.GetAsync("/api/users");
        
        response.EnsureSuccessStatusCode(); 
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Opcional: Deserializamos para garantizar que retorna un Array
        var users = await response.Content.ReadFromJsonAsync<App.Application.DTOs.UsuarioDto[]>();
        users.Should().NotBeNull();
    }

    [Fact]
    public async Task Swagger_Endpoint_ShouldReturnOk_InDevelopment()
    {
        // Forzamos el environment a Development para que Swagger cargue
        var client = _factory.WithWebHostBuilder(builder => 
        {
            builder.UseEnvironment("Development");
        }).CreateClient();

        var response = await client.GetAsync("/swagger/index.html");

        response.EnsureSuccessStatusCode();
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
