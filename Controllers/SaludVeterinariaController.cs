using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proyecto_zoologico.Models;

namespace proyecto_zoologico.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SaludVeterinariaController : ControllerBase
{
    private readonly ZoologicoContext _context;

    public SaludVeterinariaController(ZoologicoContext context)
    {
        _context = context;
    }

    [HttpGet("alertas")]
    [Authorize]
    public async Task<IActionResult> ObtenerAlertas()
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr))
        {
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });
        }
        var userId = int.Parse(userIdStr);

        IQueryable<Alerta_salud> query = _context.Alerta_saluds;

        if (userRole == "Cuidador")
        {
            query = query.Where(a => a.cuidador_id == userId);
        }

        var alertas = await query
            .OrderByDescending(a => a.fecha_hora)
            .ToListAsync();

        return Ok(alertas);
    }

    [HttpGet("alertas/{id}")]
    [Authorize]
    public async Task<IActionResult> ObtenerAlertaPorId(int id)
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr))
        {
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });
        }
        var userId = int.Parse(userIdStr);

        var alerta = await _context.Alerta_saluds.FindAsync(id);

        if (alerta == null)
        {
            return NotFound(new { mensaje = "Alerta no encontrada." });
        }

        if (userRole == "Cuidador" && alerta.cuidador_id != userId)
        {
            return Forbid();
        }

        return Ok(alerta);
    }

    [HttpGet("alertas/animal/{animalId}")]
    [Authorize]
    public async Task<IActionResult> ObtenerAlertasPorAnimal(int animalId)
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr))
        {
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });
        }
        var userId = int.Parse(userIdStr);

        var animalExiste = await _context.Animals.AnyAsync(a => a.id_animal == animalId);
        if (!animalExiste)
        {
            return NotFound(new { mensaje = "Animal no encontrado." });
        }

        IQueryable<Alerta_salud> query = _context.Alerta_saluds.Where(a => a.animal_id == animalId);

        if (userRole == "Cuidador")
        {
            query = query.Where(a => a.cuidador_id == userId);
        }

        var alertas = await query
            .OrderByDescending(a => a.fecha_hora)
            .ToListAsync();

        return Ok(alertas);
    }

    [HttpPost("alertas")]
    [Authorize(Roles = "Administrador,Cuidador")]
    public async Task<IActionResult> CrearAlerta([FromBody] Alerta_salud alerta)
    {
        if (string.IsNullOrWhiteSpace(alerta.descripcion))
        {
            return BadRequest(new { mensaje = "La descripción es obligatoria." });
        }

        var animalExiste = await _context.Animals.AnyAsync(a => a.id_animal == alerta.animal_id);
        if (!animalExiste)
        {
            return BadRequest(new { mensaje = "El animal especificado no existe." });
        }

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr))
        {
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });
        }
        var userId = int.Parse(userIdStr);
        var userRole = User.FindFirstValue(ClaimTypes.Role);

        if (userRole == "Cuidador")
        {
            alerta.cuidador_id = userId;
        }
        else
        {
            var cuidadorExiste = await _context.Personals.AnyAsync(p => p.id_personal == alerta.cuidador_id);
            if (!cuidadorExiste)
            {
                return BadRequest(new { mensaje = "El cuidador especificado no existe." });
            }
        }

        var siguienteId = await _context.Alerta_saluds.MaxAsync(a => (int?)a.id_alerta) ?? 0;
        alerta.id_alerta = siguienteId + 1;
        alerta.fecha_hora = DateTime.Now;
        alerta.estado = "Activo";

        _context.Alerta_saluds.Add(alerta);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerAlertaPorId), new { id = alerta.id_alerta }, alerta);
    }

    [HttpPut("alertas/{id}")]
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> ActualizarAlerta(int id, [FromBody] Alerta_salud alertaActualizada)
    {
        var alerta = await _context.Alerta_saluds.FindAsync(id);

        if (alerta == null)
        {
            return NotFound(new { mensaje = "Alerta no encontrada." });
        }

        alerta.descripcion = alertaActualizada.descripcion;
        alerta.estado = alertaActualizada.estado;

        await _context.SaveChangesAsync();
        return Ok(alerta);
    }

    [HttpDelete("alertas/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> EliminarAlerta(int id)
    {
        var alerta = await _context.Alerta_saluds.FindAsync(id);

        if (alerta == null)
        {
            return NotFound(new { mensaje = "Alerta no encontrada." });
        }

        alerta.estado = "Inactivo";
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Alerta desactivada correctamente." });
    }

    [HttpGet("tratamientos")]
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> ObtenerTratamientos()
    {
        var tratamientos = await _context.Tratamientos
            .OrderByDescending(t => t.id_tratamiento)
            .ToListAsync();

        return Ok(tratamientos);
    }

    [HttpGet("tratamientos/{id}")]
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> ObtenerTratamientoPorId(int id)
    {
        var tratamiento = await _context.Tratamientos.FindAsync(id);

        if (tratamiento == null)
        {
            return NotFound(new { mensaje = "Tratamiento no encontrado." });
        }

        return Ok(tratamiento);
    }

    [HttpGet("tratamientos/alerta/{alertaId}")]
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> ObtenerTratamientosPorAlerta(int alertaId)
    {
        var alertaExiste = await _context.Alerta_saluds.AnyAsync(a => a.id_alerta == alertaId);
        if (!alertaExiste)
        {
            return NotFound(new { mensaje = "Alerta no encontrada." });
        }

        var tratamientos = await _context.Tratamientos
            .Where(t => t.alerta_id == alertaId)
            .OrderByDescending(t => t.id_tratamiento)
            .ToListAsync();

        return Ok(tratamientos);
    }

    [HttpPost("tratamientos")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> CrearTratamiento([FromBody] Tratamiento tratamiento)
    {
        if (string.IsNullOrWhiteSpace(tratamiento.diagnostico) || string.IsNullOrWhiteSpace(tratamiento.plan_cuidado))
        {
            return BadRequest(new { mensaje = "Diagnóstico y plan de cuidado son obligatorios." });
        }

        var alertaExiste = await _context.Alerta_saluds.AnyAsync(a => a.id_alerta == tratamiento.alerta_id);
        if (!alertaExiste)
        {
            return BadRequest(new { mensaje = "La alerta especificada no existe." });
        }

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr))
        {
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });
        }
        var userId = int.Parse(userIdStr);
        tratamiento.veterinario_id = userId;

        var siguienteId = await _context.Tratamientos.MaxAsync(t => (int?)t.id_tratamiento) ?? 0;
        tratamiento.id_tratamiento = siguienteId + 1;
        tratamiento.estado = "Activo";

        _context.Tratamientos.Add(tratamiento);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerTratamientoPorId), new { id = tratamiento.id_tratamiento }, tratamiento);
    }

    [HttpPut("tratamientos/{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> ActualizarTratamiento(int id, [FromBody] Tratamiento tratamientoActualizado)
    {
        var tratamiento = await _context.Tratamientos.FindAsync(id);

        if (tratamiento == null)
        {
            return NotFound(new { mensaje = "Tratamiento no encontrado." });
        }

        tratamiento.diagnostico = tratamientoActualizado.diagnostico;
        tratamiento.plan_cuidado = tratamientoActualizado.plan_cuidado;
        tratamiento.estado = tratamientoActualizado.estado;

        await _context.SaveChangesAsync();
        return Ok(tratamiento);
    }

    [HttpDelete("tratamientos/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> EliminarTratamiento(int id)
    {
        var tratamiento = await _context.Tratamientos.FindAsync(id);

        if (tratamiento == null)
        {
            return NotFound(new { mensaje = "Tratamiento no encontrado." });
        }

        tratamiento.estado = "Inactivo";
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Tratamiento desactivado correctamente." });
    }

    [HttpGet("reportes/alertas-activas")]
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> ReporteAlertasActivas()
    {
        var alertasActivas = await _context.Alerta_saluds
            .Where(a => a.estado == "Activo")
            .OrderByDescending(a => a.fecha_hora)
            .ToListAsync();

        return Ok(alertasActivas);
    }

    [HttpGet("reportes/tratamientos-en-curso")]
    [Authorize(Roles = "Administrador,Veterinario")]
    public async Task<IActionResult> ReporteTratamientosEnCurso()
    {
        var tratamientosEnCurso = await _context.Tratamientos
            .Where(t => t.estado == "Activo")
            .OrderByDescending(t => t.id_tratamiento)
            .ToListAsync();

        return Ok(tratamientosEnCurso);
    }

}
