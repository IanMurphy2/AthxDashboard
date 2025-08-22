using AthxDashboard.Entities;
using Microsoft.EntityFrameworkCore;

namespace AthxDashboard.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Athlete> Athletes { get; set; }
        public DbSet<Coach> Coaches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración TPT: cada tipo en su propia tabla
            modelBuilder.Entity<Athlete>().ToTable("Athletes");
            modelBuilder.Entity<Coach>().ToTable("Coaches");
        }

    }
}
