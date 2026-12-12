namespace HemolinkWeb.Models;

public class Donacion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DonanteId { get; set; }
    public Guid SolicitudId { get; set; }
    public Guid BancoId { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public string? CitaQr { get; set; }
}