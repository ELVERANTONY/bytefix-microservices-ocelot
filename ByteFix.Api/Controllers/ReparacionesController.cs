using ByteFix.Entidades.DTOs;
using ByteFix.Entidades.Exceptions;
using ByteFix.Negocio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ByteFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReparacionesController : ControllerBase
{
    private readonly IReparacionService _service;

    public ReparacionesController(IReparacionService service)
    {
        _service = service;
    }

    /// <summary>AUTENTICADO (Cualquier rol): Lista reparaciones con filtros por técnico, estado, prioridad y texto.</summary>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<ReparacionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<ReparacionDto>>> GetAll(
        [FromQuery] int? tecnicoId,
        [FromQuery] string? estado,
        [FromQuery] string? prioridad,
        [FromQuery] string? buscar)
    {
        var reparaciones = await _service.GetAllAsync(tecnicoId, estado, prioridad, buscar);
        return Ok(reparaciones);
    }

    /// <summary>AUTENTICADO (Cualquier rol): Obtiene una reparación por su Id.</summary>
    [HttpGet("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ReparacionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReparacionDto>> GetById(int id)
    {
        var reparacion = await _service.GetByIdAsync(id);
        if (reparacion is null)
            return NotFound(new { mensaje = $"No se encontró la reparación con Id {id}." });

        return Ok(reparacion);
    }

    /// <summary>SOLO COORDINADOR: Registra una nueva orden de reparación de equipo.</summary>
    [HttpPost]
    [Authorize(Roles = "Coordinador")]
    [ProducesResponseType(typeof(ReparacionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReparacionDto>> Create([FromBody] ReparacionCrearDto dto)
    {
        try
        {
            var creado = await _service.CrearAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.ReparacionId }, creado);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    /// <summary>COORDINADOR O TECNICO: Actualiza los detalles o estado de la reparación.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Coordinador,Tecnico")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] ReparacionActualizarDto dto)
    {
        if (id != dto.ReparacionId)
            return BadRequest(new { mensaje = "El Id de la ruta no coincide con el Id del cuerpo." });

        try
        {
            var actualizado = await _service.ActualizarAsync(id, dto);
            if (!actualizado)
                return NotFound(new { mensaje = $"No se encontró la reparación con Id {id}." });

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    /// <summary>SOLO COORDINADOR: Elimina una reparación que todavía no fue entregada.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Coordinador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var eliminado = await _service.EliminarAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = $"No se encontró la reparación con Id {id}." });

            return NoContent();
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}
