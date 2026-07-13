using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proyecto_zoologico.Models;

namespace proyecto_zoologico.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AnimalesController : ControllerBase
{
    private readonly ZoologicoContext _context;

    public AnimalesController(ZoologicoContext context)
    {
        _context = context;
    }

    [HttpGet("animal")]
    [Authorize]
    public async Task<IActionResult> ObtenerAnimales()
    {
        var animales = await _context.Animals
            .OrderBy(a => a.nombre)
            .ToListAsync();

        return Ok(animales);
    }

    [HttpGet("animal/{id}")]
    [Authorize]
    public async Task<IActionResult> ObtenerAnimalPorId(int id)
    {
        var animal = await _context.Animals.FindAsync(id);

        if (animal == null)
        {
            return NotFound(new { mensaje = "Animal no encontrado." });
        }

        return Ok(animal);
    }

    [HttpPost("animal")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CrearAnimal([FromBody] Animal animal)
    {
        if (string.IsNullOrWhiteSpace(animal.nombre) || string.IsNullOrWhiteSpace(animal.especie))
        {
            return BadRequest(new { mensaje = "Nombre y especie son obligatorios." });
        }

        var zonaExiste = await _context.Zonas.AnyAsync(z => z.id_zona == animal.zona_id);
        if (!zonaExiste)
        {
            return BadRequest(new { mensaje = "La zona especificada no existe." });
        }

        var siguienteId = await _context.Animals.MaxAsync(a => (int?)a.id_animal) ?? 0;
        animal.id_animal = siguienteId + 1;

        _context.Animals.Add(animal);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerAnimalPorId), new { id = animal.id_animal }, animal);
    }

    [HttpPut("animal/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ActualizarAnimal(int id, [FromBody] Animal animalActualizado)
    {
        var animal = await _context.Animals.FindAsync(id);

        if (animal == null)
        {
            return NotFound(new { mensaje = "Animal no encontrado." });
        }

        var zonaExiste = await _context.Zonas.AnyAsync(z => z.id_zona == animalActualizado.zona_id);
        if (!zonaExiste)
        {
            return BadRequest(new { mensaje = "La zona especificada no existe." });
        }

        animal.nombre = animalActualizado.nombre;
        animal.especie = animalActualizado.especie;
        animal.raza = animalActualizado.raza;
        animal.fecha_nacimiento = animalActualizado.fecha_nacimiento;
        animal.fecha_ingreso = animalActualizado.fecha_ingreso;
        animal.estado_salud = animalActualizado.estado_salud;
        animal.zona_id = animalActualizado.zona_id;
        animal.horario_activo = animalActualizado.horario_activo;
        animal.horario_siesta = animalActualizado.horario_siesta;

        await _context.SaveChangesAsync();
        return Ok(animal);
    }

    [HttpDelete("animal/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> EliminarAnimal(int id)
    {
        var animal = await _context.Animals.FindAsync(id);

        if (animal == null)
        {
            return NotFound(new { mensaje = "Animal no encontrado." });
        }

        _context.Animals.Remove(animal);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Animal eliminado correctamente." });
    }

    [HttpGet("animal/por-zona/{zonaId}")]
    [Authorize]
    public async Task<IActionResult> ObtenerAnimalesPorZona(int zonaId)
    {
        var zonaExiste = await _context.Zonas.AnyAsync(z => z.id_zona == zonaId);
        if (!zonaExiste)
        {
            return NotFound(new { mensaje = "Zona no encontrada." });
        }

        var animales = await _context.Animals
            .Where(a => a.zona_id == zonaId)
            .OrderBy(a => a.nombre)
            .ToListAsync();

        return Ok(animales);
    }

    [HttpGet("animal/por-estado-salud/{estadoSalud}")]
    [Authorize]
    public async Task<IActionResult> ObtenerAnimalesPorEstadoSalud(string estadoSalud)
    {
        var animales = await _context.Animals
            .Where(a => a.estado_salud == estadoSalud)
            .OrderBy(a => a.nombre)
            .ToListAsync();

        return Ok(animales);
    }

    [HttpGet("reporte/cantidad-por-zona")]
    [Authorize]
    public async Task<IActionResult> ReporteCantidadAnimalesPorZona()
    {
        var reporte = await _context.Zonas
            .Select(z => new
            {
                zona_id = z.id_zona,
                nombre_zona = z.nombre,
                cantidad_animales = _context.Animals.Count(a => a.zona_id == z.id_zona)
            })
            .OrderBy(r => r.nombre_zona)
            .ToListAsync();

        return Ok(reporte);
    }

    [HttpGet("horarios")]
    [Authorize]
    public async Task<IActionResult> ObtenerHorarios()
    {
        var horarios = await _context.Horario_necesidads
            .OrderBy(h => h.hora_inicio)
            .ToListAsync();

        return Ok(horarios);
    }

    [HttpGet("horarios/{id}")]
    [Authorize]
    public async Task<IActionResult> ObtenerHorarioPorId(int id)
    {
        var horario = await _context.Horario_necesidads.FindAsync(id);

        if (horario == null)
        {
            return NotFound(new { mensaje = "Horario no encontrado." });
        }

        return Ok(horario);
    }

    [HttpGet("{animalId}/horarios")]
    [Authorize]
    public async Task<IActionResult> ObtenerHorariosPorAnimal(int animalId)
    {
        var animalExiste = await _context.Animals.AnyAsync(a => a.id_animal == animalId);
        if (!animalExiste)
        {
            return NotFound(new { mensaje = "Animal no encontrado." });
        }

        var horarios = await _context.Horario_necesidads
            .Where(h => h.animal_id == animalId)
            .OrderBy(h => h.hora_inicio)
            .ToListAsync();

        return Ok(horarios);
    }

    [HttpPost("horarios")]
    [Authorize(Roles = "Administrador,Cuidador")]
    public async Task<IActionResult> CrearHorario([FromBody] Horario_necesidad horario)
    {
        if (string.IsNullOrWhiteSpace(horario.tipo_necesidad) || string.IsNullOrWhiteSpace(horario.frecuencia))
        {
            return BadRequest(new { mensaje = "Tipo de necesidad y frecuencia son obligatorios." });
        }

        var animalExiste = await _context.Animals.AnyAsync(a => a.id_animal == horario.animal_id);
        if (!animalExiste)
        {
            return BadRequest(new { mensaje = "El animal especificado no existe." });
        }

        var personalExiste = await _context.Personals.AnyAsync(p => p.id_personal == horario.personal_id);
        if (!personalExiste)
        {
            return BadRequest(new { mensaje = "El personal especificado no existe." });
        }

        if (horario.hora_fin <= horario.hora_inicio)
        {
            return BadRequest(new { mensaje = "La hora fin debe ser posterior a la hora inicio." });
        }

        var siguienteId = await _context.Horario_necesidads.MaxAsync(h => (int?)h.id_necesidad) ?? 0;
        horario.id_necesidad = siguienteId + 1;
        horario.estado = "Activo";

        _context.Horario_necesidads.Add(horario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerHorarioPorId), new { id = horario.id_necesidad }, horario);
    }

    [HttpPut("horarios/{id}")]
    [Authorize(Roles = "Administrador,Cuidador")]
    public async Task<IActionResult> ActualizarHorario(int id, [FromBody] Horario_necesidad horarioActualizado)
    {
        var horario = await _context.Horario_necesidads.FindAsync(id);

        if (horario == null)
        {
            return NotFound(new { mensaje = "Horario no encontrado." });
        }

        var animalExiste = await _context.Animals.AnyAsync(a => a.id_animal == horarioActualizado.animal_id);
        if (!animalExiste)
        {
            return BadRequest(new { mensaje = "El animal especificado no existe." });
        }

        var personalExiste = await _context.Personals.AnyAsync(p => p.id_personal == horarioActualizado.personal_id);
        if (!personalExiste)
        {
            return BadRequest(new { mensaje = "El personal especificado no existe." });
        }

        if (horarioActualizado.hora_fin <= horarioActualizado.hora_inicio)
        {
            return BadRequest(new { mensaje = "La hora fin debe ser posterior a la hora inicio." });
        }

        horario.animal_id = horarioActualizado.animal_id;
        horario.personal_id = horarioActualizado.personal_id;
        horario.tipo_necesidad = horarioActualizado.tipo_necesidad;
        horario.frecuencia = horarioActualizado.frecuencia;
        horario.hora_inicio = horarioActualizado.hora_inicio;
        horario.hora_fin = horarioActualizado.hora_fin;
        horario.detalles = horarioActualizado.detalles;
        horario.estado = horarioActualizado.estado;

        await _context.SaveChangesAsync();
        return Ok(horario);
    }

    [HttpDelete("horarios/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> EliminarHorario(int id)
    {
        var horario = await _context.Horario_necesidads.FindAsync(id);

        if (horario == null)
        {
            return NotFound(new { mensaje = "Horario no encontrado." });
        }

        horario.estado = "Inactivo";
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Horario desactivado correctamente." });
    }
}
