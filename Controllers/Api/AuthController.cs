using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HemolinkWeb.Data;
using HemolinkWeb.Models;

namespace HemolinkWeb.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly HemolinkDbContext _db;
    public AuthController(HemolinkDbContext db) => _db = db;

    public record RegistroDto(string Telefono, string Nombre, string Rol);

    [HttpPost("registro")]
    public async Task<IActionResult> Registro([FromBody] RegistroDto dto)
    {
        var u = await _db.Usuarios.FirstOrDefaultAsync(x => x.Telefono == dto.Telefono);
        if (u == null)
        {
            u = new Usuario { Telefono = dto.Telefono, Nombre = dto.Nombre, Rol = dto.Rol, Verificado = true };
            _db.Usuarios.Add(u);
            await _db.SaveChangesAsync();
        }
        return Ok(new { usuario = new { u.Id, u.Telefono, u.Nombre, u.Rol }, mensaje = "OTP simulado: 123456" });
    }

    public record VerificarDto(string Telefono, string Otp);
    [HttpPost("verificar")]
    public async Task<IActionResult> Verificar([FromBody] VerificarDto dto)
    {
        if (dto.Otp != "123456") return BadRequest(new { error = "OTP inválido" });
        var u = await _db.Usuarios.FirstOrDefaultAsync(x => x.Telefono == dto.Telefono);
        if (u == null) return NotFound(new { error = "Usuario no existe" });
        return Ok(new { usuario = new { u.Id, u.Nombre, u.Rol } });
    }
}