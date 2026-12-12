using HemolinkWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace HemolinkWeb.Services;

public class MatchingService
{
    private readonly HemolinkDbContext _db;
    public MatchingService(HemolinkDbContext db) => _db = db;

    private static readonly Dictionary<string, string[]> Matriz = new()
    {
        ["O-"] = new[] { "O-", "O+", "A-", "A+", "B-", "B+", "AB-", "AB+" },
        ["O+"] = new[] { "O+", "A+", "B+", "AB+" },
        ["A-"] = new[] { "A-", "A+", "AB-", "AB+" },
        ["A+"] = new[] { "A+", "AB+" },
        ["B-"] = new[] { "B-", "B+", "AB-", "AB+" },
        ["B+"] = new[] { "B+", "AB+" },
        ["AB-"] = new[] { "AB-", "AB+" },
        ["AB+"] = new[] { "AB+" }
    };

    public static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    public async Task<List<object>> BuscarAsync(string tipoReq, double latC, double lonC, int radioKm)
    {
        var compatibles = Matriz.GetValueOrDefault(tipoReq, Array.Empty<string>());
        var donantes = await _db.Donantes
            .Where(d => compatibles.Contains(d.TipoSangre!) && d.Elegible && d.Lat != null && d.Lon != null)
            .ToListAsync();

        return donantes
            .Select(d => new {
                d.Id,
                d.TipoSangre,
                d.Lat,
                d.Lon,
                DistanciaKm = Math.Round(HaversineKm(latC, lonC, d.Lat!.Value, d.Lon!.Value), 2)
            })
            .Where(x => x.DistanciaKm <= radioKm)
            .OrderBy(x => x.DistanciaKm)
            .Cast<object>()
            .ToList();
    }
}