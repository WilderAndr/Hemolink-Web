namespace HemolinkWeb.Models;

public class Solicitud
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BancoId { get; set; }
    public BancoSangre? Banco { get; set; }
    public string TipoRequerido { get; set; } = "O+";
    public int UnidadesRequeridas { get; set; }
    public int UnidadesCubiertas { get; set; }
    public string Urgencia { get; set; } = "media";
    public string? CentroDestino { get; set; }
    public double LatCentro { get; set; }
    public double LonCentro { get; set; }
    public int RadioKm { get; set; } = 10;
    public DateTime? FechaLimite { get; set; }
    public string Estado { get; set; } = "pendiente";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}