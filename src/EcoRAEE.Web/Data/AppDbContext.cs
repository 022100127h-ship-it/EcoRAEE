using EcoRAEE.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE.Web.Data;

/// <summary>
/// Contexto de base de datos de EcoRAEE UAC (MySQL + EF Core).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Campania> Campanias => Set<Campania>();
    public DbSet<Participante> Participantes => Set<Participante>();
    public DbSet<MaterialEducativo> Materiales => Set<MaterialEducativo>();
    public DbSet<RecoleccionRAEE> Recolecciones => Set<RecoleccionRAEE>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Al eliminar una campaña se eliminan sus participantes y recolecciones asociadas.
        modelBuilder.Entity<Participante>()
            .HasOne(p => p.Campania)
            .WithMany(c => c.Participantes)
            .HasForeignKey(p => p.CampaniaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RecoleccionRAEE>()
            .HasOne(r => r.Campania)
            .WithMany(c => c.Recolecciones)
            .HasForeignKey(r => r.CampaniaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Enums almacenados como texto para legibilidad en la base de datos.
        modelBuilder.Entity<Participante>()
            .Property(p => p.Tipo).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<MaterialEducativo>()
            .Property(m => m.Tipo).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<RecoleccionRAEE>()
            .Property(r => r.Tipo).HasConversion<string>().HasMaxLength(30);
    }
}
