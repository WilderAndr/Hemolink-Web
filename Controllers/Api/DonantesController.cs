using Microsoft.AspNetCore.Mvc;
using HemolinkWeb.Data;
using HemolinkWeb.Models;
using HemolinkWeb.Services;

namespace HemolinkWeb.Controllers.Api;

[ApiController]
[Route("api/donantes")] // Esta es la ruta que Android está buscando
public class DonantesController : ControllerBase
{
    private readonly HemolinkDbContext _db;
    private readonly ElegibilidadService _eleg;

    public DonantesController(HemolinkDbContext db, ElegibilidadService eleg)
    {
        _db = db;
        _eleg = eleg;
    }

    public class PerfilDto
    {
        public Guid UsuarioId { get; set; }
        public string TipoSangre { get; set; } = "";
        public decimal PesoKg { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public DateTime? FechaUltimaDonacion { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
    }

    [HttpPost("perfil")]
    public async Task<IActionResult> CrearPerfil([FromBody] PerfilDto dto)
    {
        try
        {
            // Calcular edad
            int? edad = dto.FechaNacimiento is null ? null :
                (int)((DateTime.UtcNow - dto.FechaNacimiento.Value).TotalDays / 365.25);

            // Calcular elegibilidad usando el servicio
            var (elegible, motivo) = _eleg.Calcular(dto.FechaUltimaDonacion, dto.PesoKg, edad);

            // Crear el donante
            var nuevoDonante = new Donante
            {
                UsuarioId = dto.UsuarioId,
                TipoSangre = dto.TipoSangre,
                PesoKg = dto.PesoKg,
                FechaNacimiento = dto.FechaNacimiento,
                FechaUltimaDonacion = dto.FechaUltimaDonacion,
                Lat = dto.Lat,
                Lon = dto.Lon,
                Elegible = elegible,
                MotivoNoElegible = motivo
            };

            _db.Donantes.Add(nuevoDonante);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                id = nuevoDonante.Id,
                elegible = nuevoDonante.Elegible,
                motivoNoElegible = nuevoDonante.MotivoNoElegible
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message, inner = ex.InnerException?.Message });
        }
    }
}