namespace HemolinkWeb.Models;

public class Donante
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public string? TipoSangre { get; set; }
    public decimal? PesoKg { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public DateTime? FechaUltimaDonacion { get; set; }
    public double? Lat { get; set; }
    public double? Lon { get; set; }
    public bool Elegible { get; set; } = true;
    public string? MotivoNoElegible { get; set; }
}