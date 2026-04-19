using Microsoft.AspNetCore.Mvc;
using App.Application.Services;
using App.Application.DTOs;
using FluentValidation;

namespace App.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UsuarioService _usuarioService;
    private readonly IValidator<CreateUsuarioRequest> _validator;

    // Inyectamos el validador
    public UsersController(UsuarioService usuarioService, IValidator<CreateUsuarioRequest> validator)
    {
        _usuarioService = usuarioService;
        _validator = validator;
    }

    // GET /api/users (Corregido a GET según REST)
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UsuarioDto>), 200)]
    public async Task<IActionResult> Listar()
    {
        var result = await _usuarioService.GetUsuariosAsync();
        return Ok(result);
    }

    // GET /api/users/{id} (Corregido a GET según REST)
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UsuarioDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Obtener(int id)
    {
        var result = await _usuarioService.GetUsuarioByIdAsync(id);
        if (result == null) return NotFound("Usuario no encontrado.");
        
        return Ok(result);
    }

   // POST /api/users
    [HttpPost]
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Crear([FromBody] CreateUsuarioRequest request)
    {
        // 1. Validar la petición con FluentValidation
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
             // Lanza la excepción de FluentValidation que será atrapada por el GlobalExceptionHandler
            throw new ValidationException(validationResult.Errors); 
        }

        // 2. Si todo está bien, pasamos al servicio
        var newId = await _usuarioService.CrearUsuarioAsync(request);
        return CreatedAtAction(nameof(Obtener), new { id = newId }, newId);
    }
}