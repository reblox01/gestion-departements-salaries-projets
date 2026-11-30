using DESKTOP_HGMOAAO.Models;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_HGMOAAO.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Departement> Departements => Set<Departement>();
        public DbSet<Salarie> Salaries => Set<Salarie>();
        public DbSet<Projet> Projets => Set<Projet>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Departement>(e =>
            {
                e.HasIndex(d => d.Code).IsUnique();
                e.Property(d => d.Code).HasMaxLength(10).IsRequired();
                e.Property(d => d.Nom).HasMaxLength(100).IsRequired();
                e.Property(d => d.Ville).HasMaxLength(100);
            });

            modelBuilder.Entity<Salarie>(e =>
            {
                e.HasIndex(s => s.Matricule).IsUnique();
                e.Property(s => s.Salaire).HasPrecision(18, 2);

                e.HasOne(s => s.Departement)
                 .WithMany(d => d.Salaries)
                 .HasForeignKey(s => s.DepartementId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // --- ÉTAPE 2 : ajout de la troisième classe (migration AjoutClasseProjet) ---
            modelBuilder.Entity<Projet>(e =>
            {
                e.HasIndex(p => p.Code).IsUnique();
                e.Property(p => p.Budget).HasPrecision(18, 2);

                e.HasOne(p => p.Responsable)
                 .WithMany(s => s.Projets)
                 .HasForeignKey(p => p.ResponsableId)
                 .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
