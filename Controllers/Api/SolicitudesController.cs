using Microsoft.AspNetCore.Mvc;
using HemolinkWeb.Data;
using HemolinkWeb.Models;

namespace HemolinkWeb.Controllers.Api;

[ApiController]
[Route("api/solicitudes")]
public class SolicitudesController : ControllerBase
{
    private readonly HemolinkDbContext _db;
    public SolicitudesController(HemolinkDbContext db) => _db = db;

    public record SolicitudDto(Guid BancoId, string TipoRequerido, int UnidadesRequeridas,
        string Urgencia, string CentroDestino, double LatCentro, double LonCentro, int RadioKm);

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] SolicitudDto dto)
    {
        var s = new Solicitud
        {
            BancoId = dto.BancoId,
            TipoRequerido = dto.TipoRequerido,
            UnidadesRequeridas = dto.UnidadesRequeridas,
            Urgencia = dto.Urgencia,
            CentroDestino = dto.CentroDestino,
            LatCentro = dto.LatCentro,
            LonCentro = dto.LonCentro,
            RadioKm = dto.RadioKm,
            Estado = "validada"
        };
        _db.Solicitudes.Add(s);
        await _db.SaveChangesAsync();
        return Ok(s);
    }

    [HttpGet]
    public async Task<IActionResult> Listar() =>
        Ok(await Task.FromResult(_db.Solicitudes.OrderByDescending(x => x.CreatedAt).ToList()));
}