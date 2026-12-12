namespace HemolinkWeb.Models;

public class BancoSangre
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public string NombreInstitucion { get; set; } = "";
    public string? Direccion { get; set; }
    public double? Lat { get; set; }
    public double? Lon { get; set; }
    public bool Validado { get; set; }
}