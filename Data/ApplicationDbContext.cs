using Microsoft.EntityFrameworkCore;
using TSI.Practico.Web.Models;

namespace TSI.Practico.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pais> Paises { get; set; }
        public DbSet<Confederacion> Confederaciones { get; set; }
        public DbSet<Deporte> Deportes { get; set; }
    }
}