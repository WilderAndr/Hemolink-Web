using System.ComponentModel.DataAnnotations;

namespace HemolinkWeb.Models;

public class Usuario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required] public string Telefono { get; set; } = "";
    [Required] public string Nombre { get; set; } = "";
    [Required] public string Rol { get; set; } = "donante";
    public bool Verificado { get; set; }
    public string? PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}