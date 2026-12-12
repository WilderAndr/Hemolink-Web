using Microsoft.EntityFrameworkCore;
using HemolinkWeb.Models;

namespace HemolinkWeb.Data;

public class HemolinkDbContext : DbContext
{
    public HemolinkDbContext(DbContextOptions<HemolinkDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Donante> Donantes => Set<Donante>();
    public DbSet<BancoSangre> BancosSangre => Set<BancoSangre>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<Donacion> Donaciones => Set<Donacion>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Usuario>().ToTable("Usuarios");
        mb.Entity<Donante>().ToTable("Donantes");
        mb.Entity<BancoSangre>().ToTable("BancosSangre");
        mb.Entity<Solicitud>().ToTable("Solicitudes");
        mb.Entity<Donacion>().ToTable("Donaciones");
    }
}