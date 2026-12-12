using Microsoft.AspNetCore.Mvc;
using HemolinkWeb.Data;
using HemolinkWeb.Services;

namespace HemolinkWeb.Controllers.Api;

[ApiController]
[Route("api/matching")]
public class MatchingController : ControllerBase
{
    private readonly HemolinkDbContext _db;
    private readonly MatchingService _match;

    public MatchingController(HemolinkDbContext db, MatchingService match)
    {
        _db = db; _match = match;
    }

    [HttpGet("{solicitudId}")]
    public async Task<IActionResult> Buscar(Guid solicitudId)
    {
        var sol = await _db.Solicitudes.FindAsync(solicitudId);
        if (sol == null) return NotFound(new { error = "Solicitud no encontrada" });

        var donantes = await _match.BuscarAsync(sol.TipoRequerido, sol.LatCentro, sol.LonCentro, sol.RadioKm);
        return Ok(new { total = donantes.Count, donantes });
    }
}