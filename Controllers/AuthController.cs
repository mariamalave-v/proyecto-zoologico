using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using proyecto_zoologico.Models;

namespace proyecto_zoologico.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ZoologicoContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(ZoologicoContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("registro")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {

        var usuarioExiste = await _context.Personals
            .FirstOrDefaultAsync(p => EF.Functions.Like(p.email, request.Email));

        if (usuarioExiste != null)
        {
            return BadRequest(new { message = "El correo ya está registrado." });
        }

        var nextId = await _context.Personals.AnyAsync() 
            ? await _context.Personals.MaxAsync(p => p.id_personal) 
            : 0;

        var normalizedRole = TraducirRol(request.Rol);

        var personal = new Personal
        {
            id_personal = nextId + 1,
            nombre = request.Nombre,
            apellido = request.Apellido,
            email = request.Email,
            contrasena = ComputeSha256Hash(request.Password),
            especialidad = request.Especialidad ?? "General",
            contacto = request.Contacto,
            rol = normalizedRole,
            estado = "Activo"
        };

        _context.Personals.Add(personal);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Usuario registrado correctamente." });
    }

    [HttpPost("iniciar-sesion")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {

        var passwordHash = ComputeSha256Hash(request.Password);
        var personal = await _context.Personals
            .FirstOrDefaultAsync(p => EF.Functions.Like(p.email, request.Email)
                && EF.Functions.Like(p.contrasena, passwordHash));

        if (personal == null)
        {
            return Unauthorized(new { message = "Credenciales incorrectas." });
        }

        var token = GenerateJwtToken(personal);
        return Ok(new { token, user = MapToResponse(personal) });
    }

    [HttpGet("perfil")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue(ClaimTypes.Name);

        if (string.IsNullOrWhiteSpace(email))
        {
            return Unauthorized(new { message = "No se pudo identificar al usuario." });
        }

        var personal = await _context.Personals
            .FirstOrDefaultAsync(p => EF.Functions.Like(p.email, email));

        if (personal == null)
        {
            return NotFound(new { message = "Usuario no encontrado." });
        }

        return Ok(MapToResponse(personal));
    }

    [HttpGet("usuarios")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Personals
            .Select(p => new UserResponse
            {
                Id = p.id_personal,
                Nombre = p.nombre,
                Apellido = p.apellido,
                Email = p.email,
                Rol = p.rol,
                Estado = p.estado ?? "Activo"
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPut("usuarios/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        var personal = await _context.Personals.FindAsync(id);
        if (personal == null)
        {
            return NotFound(new { message = "Usuario no encontrado." });
        }

        personal.nombre = request.Nombre;
        personal.apellido = request.Apellido;
        personal.especialidad = request.Especialidad ?? "General";
        personal.contacto = request.Contacto;
        personal.rol = TraducirRol(request.Rol);

        await _context.SaveChangesAsync();

        return Ok(new { message = "Usuario actualizado correctamente." });
    }

    [HttpDelete("usuarios/{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var personal = await _context.Personals.FindAsync(id);
        if (personal == null)
        {
            return NotFound(new { message = "Usuario no encontrado." });
        }

        _context.Personals.Remove(personal);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Usuario eliminado correctamente." });
    }

    [HttpPut("cambiar-contrasena")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue(ClaimTypes.Name);

        if (string.IsNullOrWhiteSpace(email))
        {
            return Unauthorized(new { message = "No se pudo identificar al usuario." });
        }

        var personal = await _context.Personals
            .FirstOrDefaultAsync(p => EF.Functions.Like(p.email, email));

        if (personal == null)
        {
            return NotFound(new { message = "Usuario no encontrado." });
        }

        var oldHash = ComputeSha256Hash(request.CurrentPassword);
        if (personal.contrasena != oldHash)
        {
            return BadRequest(new { message = "La contraseña actual es incorrecta." });
        }

        personal.contrasena = ComputeSha256Hash(request.NewPassword);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Contraseña actualizada correctamente." });
    }

    [HttpPut("usuarios/{id}/estado")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ChangeState(int id, [FromBody] ChangeStateRequest request)
    {
        var personal = await _context.Personals.FindAsync(id);
        if (personal == null)
        {
            return NotFound(new { message = "Usuario no encontrado." });
        }

        if (request.Estado != "Activo" && request.Estado != "Inactivo")
        {
            return BadRequest(new { message = "Estado inválido. Debe ser 'Activo' o 'Inactivo'." });
        }

        personal.estado = request.Estado;
        await _context.SaveChangesAsync();

        return Ok(new { message = $"El estado del usuario ha sido cambiado a {request.Estado}." });
    }

    private string GenerateJwtToken(Personal personal)
    {
        var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no está configurado");
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "zoologico-api";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "zoologico-client";
        var expiresMinutes = int.TryParse(_configuration["Jwt:ExpiresMinutes"], out var minutes) ? minutes : 60;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, personal.id_personal.ToString()),
            new Claim(ClaimTypes.Name, personal.email),
            new Claim(ClaimTypes.Email, personal.email),
            new Claim(ClaimTypes.Role, (personal.rol ?? "Cuidador").Trim())
        };

        var keyBytes = SHA256.HashData(Encoding.UTF8.GetBytes(jwtKey));
        var key = new SymmetricSecurityKey(keyBytes);
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string ComputeSha256Hash(string rawData)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToBase64String(bytes);
    }

    private static UserResponse MapToResponse(Personal personal)
    {
        return new UserResponse
        {
            Id = personal.id_personal,
            Nombre = personal.nombre,
            Apellido = personal.apellido,
            Email = personal.email,
            Rol = personal.rol,
            Estado = personal.estado ?? "Activo"
        };
    }

    private static string TraducirRol(int rol)
    {
        return rol switch
        {
            1 => "Administrador",
            3 => "Veterinario",
            _ => "Cuidador"
        };
    }
}
