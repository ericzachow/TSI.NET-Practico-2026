using Microsoft.EntityFrameworkCore;
using TSI.Practico.Web.Models;

namespace TSI.Practico.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // ✅ Estos DbSets son OBLIGATORIOS para que EF Core mapee las tablas
    public DbSet<Pais> Paises { get; set; }
    public DbSet<Confederacion> Confederaciones { get; set; }
    public DbSet<Deporte> Deportes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar relaciones si es necesario
        modelBuilder.Entity<Pais>()
            .HasOne(p => p.Confederacion)
            .WithMany()
            .HasForeignKey(p => p.ConfederacionId);
    }
}