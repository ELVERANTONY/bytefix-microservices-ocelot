using System.Security.Claims;
using ByteFix.Entidades.DTOs;
using ByteFix.Entidades.Exceptions;
using ByteFix.Negocio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ByteFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registro de un nuevo usuario (público). Retorna 201 Created.
    /// </summary>
    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registro([FromBody] RegistroDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            await _authService.RegistrarAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new { mensaje = "Usuario registrado exitosamente." });
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Inicio de sesión. Retorna 200 Ok con TokenDto o 401 Unauthorized si las credenciales fallan.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var tokenDto = await _authService.LoginAsync(dto);
        if (tokenDto == null)
        {
            return Unauthorized(new { mensaje = "Credenciales inválidas. Correo o contraseña incorrectos." });
        }

        return Ok(tokenDto);
    }

    /// <summary>
    /// Perfil del usuario autenticado. Lee claims de User.Claims (sin consultar la BD).
    /// </summary>
    [HttpGet("perfil")]
    [Authorize]
    [ProducesResponseType(typeof(PerfilDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult ObtenerPerfil()
    {
        var correo = User.FindFirstValue(ClaimTypes.Email) 
                     ?? User.FindFirstValue("email") 
                     ?? "desconocido";

        var rol = User.FindFirstValue(ClaimTypes.Role) 
                  ?? User.FindFirstValue("rol") 
                  ?? "SinRol";

        var perfil = new PerfilDto
        {
            Correo = correo,
            Rol = rol
        };

        return Ok(perfil);
    }
}
