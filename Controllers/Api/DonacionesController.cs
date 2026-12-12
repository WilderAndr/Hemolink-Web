using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HemolinkWeb.Data;
using HemolinkWeb.Models;

namespace HemolinkWeb.Controllers.Api;

[ApiController]
[Route("api/donaciones")]
public class DonacionesController : ControllerBase
{
    private readonly HemolinkDbContext _db;
    public DonacionesController(HemolinkDbContext db) => _db = db;

    public record DonacionDto(Guid DonanteId, Guid SolicitudId, Guid BancoId);

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] DonacionDto dto)
    {
        var don = new Donacion
        {
            DonanteId = dto.DonanteId,
            SolicitudId = dto.SolicitudId,
            BancoId = dto.BancoId,
            CitaQr = $"HEMOLINK:{dto.SolicitudId}"
        };
        _db.Donaciones.Add(don);

        var donante = await _db.Donantes.FindAsync(dto.DonanteId);
        if (donante != null)
        {
            donante.FechaUltimaDonacion = DateTime.UtcNow;
            donante.Elegible = false;
            donante.MotivoNoElegible = "Donación reciente (esperar 120 días)";
        }
        var sol = await _db.Solicitudes.FindAsync(dto.SolicitudId);
        if (sol != null) sol.UnidadesCubiertas++;

        await _db.SaveChangesAsync();
        return Ok(don);
    }
}