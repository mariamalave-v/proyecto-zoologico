using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proyecto_zoologico.Models;

namespace proyecto_zoologico.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ZonasVisitasController : ControllerBase
{
    private readonly ZoologicoContext _context;

    public ZonasVisitasController(ZoologicoContext context)
    {
        _context = context;
    }

    [HttpGet("zonas")]
    [Authorize]
    public async Task<IActionResult> ObtenerZonas()
    {
        var zonas = await _context.Zonas
            .OrderBy(z => z.nombre)
            .ToListAsync();

        return Ok(zonas);
    }

    [HttpGet("zonas/{id}")]
    [Authorize]
    public async Task<IActionResult> ObtenerZonaPorId(int id)
    {
        var zona = await _context.Zonas.FindAsync(id);

        if (zona == null)
        {
            return NotFound(new { mensaje = "Zona no encontrada." });
        }

        return Ok(zona);
    }

    [HttpPost("zonas")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CrearZona([FromBody] Zona zona)
    {
        if (string.IsNullOrWhiteSpace(zona.nombre) || string.IsNullOrWhiteSpace(zona.tipo_habitad))
        {
            return BadRequest(new { mensaje = "Nombre y tipo de hábitat son obligatorios." });
        }

        var siguienteId = await _context.Zonas.MaxAsync(z => (int?)z.id_zona) ?? 0;
        zona.id_zona = siguienteId + 1;

        _context.Zonas.Add(zona);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerZonaPorId), new { id = zona.id_zona }, zona);
    }

    [HttpPut("zonas/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ActualizarZona(int id, [FromBody] Zona zonaActualizada)
    {
        var zona = await _context.Zonas.FindAsync(id);

        if (zona == null)
        {
            return NotFound(new { mensaje = "Zona no encontrada." });
        }

        zona.nombre = zonaActualizada.nombre;
        zona.tipo_habitad = zonaActualizada.tipo_habitad;
        zona.capacidad = zonaActualizada.capacidad;
        zona.ubicacion = zonaActualizada.ubicacion;
        zona.estado = zonaActualizada.estado;

        await _context.SaveChangesAsync();
        return Ok(zona);
    }

    [HttpDelete("zonas/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> EliminarZona(int id)
    {
        var zona = await _context.Zonas.FindAsync(id);

        if (zona == null)
        {
            return NotFound(new { mensaje = "Zona no encontrada." });
        }

        var tieneAnimales = await _context.Animals.AnyAsync(a => a.zona_id == id);
        if (tieneAnimales)
        {
            return BadRequest(new { mensaje = "No se puede eliminar una zona con animales registrados." });
        }

        _context.Zonas.Remove(zona);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Zona eliminada correctamente." });
    }

    [HttpGet("aforo")]
    [Authorize]
    public async Task<IActionResult> ObtenerAforo()
    {
        var aforo = await _context.Aforo_visitantes
            .OrderBy(a => a.id_aforo)
            .ToListAsync();

        return Ok(aforo);
    }

    [HttpGet("aforo/{id}")]
    [Authorize]
    public async Task<IActionResult> ObtenerAforoPorId(int id)
    {
        var aforo = await _context.Aforo_visitantes.FindAsync(id);

        if (aforo == null)
        {
            return NotFound(new { mensaje = "Registro de aforo no encontrado." });
        }

        return Ok(aforo);
    }

    [HttpPost("aforo")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CrearAforo([FromBody] Aforo_visitante aforo)
    {
        var siguienteId = await _context.Aforo_visitantes.MaxAsync(a => (int?)a.id_aforo) ?? 0;
        aforo.id_aforo = siguienteId + 1;

        _context.Aforo_visitantes.Add(aforo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerAforoPorId), new { id = aforo.id_aforo }, aforo);
    }

    [HttpPut("aforo/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ActualizarAforo(int id, [FromBody] Aforo_visitante aforoActualizado)
    {
        var aforo = await _context.Aforo_visitantes.FindAsync(id);

        if (aforo == null)
        {
            return NotFound(new { mensaje = "Registro de aforo no encontrado." });
        }

        aforo.zona_id = aforoActualizado.zona_id;
        aforo.capacidad_max = aforoActualizado.capacidad_max;
        aforo.personas_actual = aforoActualizado.personas_actual;
        aforo.estado = aforoActualizado.estado;

        await _context.SaveChangesAsync();
        return Ok(aforo);
    }

    [HttpGet("visitas")]
    [Authorize]
    public async Task<IActionResult> ObtenerVisitas()
    {
        var visitas = await _context.Visita
            .OrderBy(v => v.fecha_entrada)
            .ToListAsync();

        return Ok(visitas);
    }

    [HttpGet("visitas/{id}")]
    [Authorize]
    public async Task<IActionResult> ObtenerVisitaPorId(int id)
    {
        var visita = await _context.Visita.FindAsync(id);

        if (visita == null)
        {
            return NotFound(new { mensaje = "Visita no encontrada." });
        }

        return Ok(visita);
    }

    [HttpPost("visitas/entrada")]
    [Authorize]
    public async Task<IActionResult> RegistrarEntrada([FromBody] Visita visita)
    {
        if (string.IsNullOrWhiteSpace(visita.nombre) || string.IsNullOrWhiteSpace(visita.apellido))
        {
            return BadRequest(new { mensaje = "Nombre y apellido son obligatorios." });
        }

        if (visita.aforo_id <= 0)
        {
            return BadRequest(new { mensaje = "Debe especificar el aforo de la zona." });
        }

        var aforo = await _context.Aforo_visitantes.FindAsync(visita.aforo_id);
        if (aforo == null)
        {
            return NotFound(new { mensaje = "Aforo no encontrado." });
        }

        if (aforo.personas_actual >= aforo.capacidad_max)
        {
            return BadRequest(new { mensaje = "No hay cupo disponible en esta zona. Aforo completo." });
        }

        if (visita.boleto_tipo > 0)
        {
            var boleto = await _context.Boletos.FindAsync(visita.boleto_tipo);
            if (boleto == null || boleto.estado.Trim() != "Activo")
            {
                return BadRequest(new { mensaje = "El tipo de boleto no es válido." });
            }
        }

        visita.codigo_boleto = "TKT-" + Guid.NewGuid().ToString("N").Substring(0, 5).ToUpper();

        var siguienteId = await _context.Visita.MaxAsync(v => (int?)v.id_visita) ?? 0;
        visita.id_visita = siguienteId + 1;
        visita.fecha_entrada = DateTime.Now;
        visita.estado = "Activo";

        aforo.personas_actual++;

        _context.Visita.Add(visita);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Entrada registrada correctamente.", visita });
    }

    [HttpPut("visitas/{id}")]
    [Authorize]
    public async Task<IActionResult> ActualizarVisita(int id, [FromBody] Visita visitaActualizada)
    {
        var visita = await _context.Visita.FindAsync(id);

        if (visita == null)
        {
            return NotFound(new { mensaje = "Visita no encontrada." });
        }

        visita.codigo_boleto = visitaActualizada.codigo_boleto;
        visita.boleto_tipo = visitaActualizada.boleto_tipo;
        visita.aforo_id = visitaActualizada.aforo_id;
        visita.nombre = visitaActualizada.nombre;
        visita.apellido = visitaActualizada.apellido;
        visita.cedula = visitaActualizada.cedula;
        visita.fecha_entrada = visitaActualizada.fecha_entrada;
        visita.fecha_salida = visitaActualizada.fecha_salida;
        visita.estado = visitaActualizada.estado;

        await _context.SaveChangesAsync();
        return Ok(visita);
    }

    [HttpDelete("visitas/{id}")]
    [Authorize]
    public async Task<IActionResult> EliminarVisita(int id)
    {
        var visita = await _context.Visita.FindAsync(id);

        if (visita == null)
        {
            return NotFound(new { mensaje = "Visita no encontrada." });
        }

        _context.Visita.Remove(visita);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Visita eliminada correctamente." });
    }

    [HttpPost("visitas/salida/{id}")]
    [Authorize]
    public async Task<IActionResult> RegistrarSalida(int id)
    {
        var visita = await _context.Visita.FindAsync(id);

        if (visita == null)
        {
            return NotFound(new { mensaje = "Visita no encontrada." });
        }

        visita.fecha_salida = DateTime.Now;
        visita.estado = "Finalizada";

        if (visita.aforo_id > 0)
        {
            var aforo = await _context.Aforo_visitantes.FindAsync(visita.aforo_id);
            if (aforo != null && aforo.personas_actual > 0)
            {
                aforo.personas_actual--;
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Salida registrada correctamente.", visita });
    }

    #region Boletos

    [HttpGet("boletos")]
    [Authorize]
    public async Task<IActionResult> ObtenerBoletos()
    {
        var boletos = await _context.Boletos
            .Where(b => b.estado == "Activo")
            .OrderBy(b => b.nombre)
            .ToListAsync();

        return Ok(boletos);
    }

    [HttpGet("boletos/{id}")]
    [Authorize]
    public async Task<IActionResult> ObtenerBoletoPorId(int id)
    {
        var boleto = await _context.Boletos.FindAsync(id);

        if (boleto == null)
        {
            return NotFound(new { mensaje = "Boleto no encontrado." });
        }

        return Ok(boleto);
    }

    [HttpPost("boletos")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CrearBoleto([FromBody] Boleto boleto)
    {
        if (string.IsNullOrWhiteSpace(boleto.nombre) || string.IsNullOrWhiteSpace(boleto.descripcion))
        {
            return BadRequest(new { mensaje = "Nombre y descripción son obligatorios." });
        }

        var siguienteId = await _context.Boletos.MaxAsync(b => (int?)b.id_boleto) ?? 0;
        boleto.id_boleto = siguienteId + 1;
        boleto.estado = "Activo";

        _context.Boletos.Add(boleto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerBoletoPorId), new { id = boleto.id_boleto }, boleto);
    }

    [HttpPut("boletos/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ActualizarBoleto(int id, [FromBody] Boleto boletoActualizado)
    {
        var boleto = await _context.Boletos.FindAsync(id);

        if (boleto == null)
        {
            return NotFound(new { mensaje = "Boleto no encontrado." });
        }

        boleto.nombre = boletoActualizado.nombre;
        boleto.descripcion = boletoActualizado.descripcion;
        boleto.costo = boletoActualizado.costo;
        boleto.estado = boletoActualizado.estado;

        await _context.SaveChangesAsync();
        return Ok(boleto);
    }

    [HttpDelete("boletos/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> EliminarBoleto(int id)
    {
        var boleto = await _context.Boletos.FindAsync(id);

        if (boleto == null)
        {
            return NotFound(new { mensaje = "Boleto no encontrado." });
        }

        boleto.estado = "Inactivo";
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Boleto desactivado correctamente." });
    }

    #endregion
}
