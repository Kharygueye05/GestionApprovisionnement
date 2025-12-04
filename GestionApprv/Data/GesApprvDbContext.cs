using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class GesApprvDbContext : DbContext
    {
        public DbSet<Fournisseur> Fournisseurs { get; set; } = null!;
        public DbSet<Article> Articles { get; set; } = null!;
        public DbSet<Approvisionnement> Approvisionnements { get; set; } = null!;
        public DbSet<ApprovisionnementDetail> ApprovisionnementDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fournisseur>().ToTable("fournisseurs");
            modelBuilder.Entity<Fournisseur>().HasKey(f => f.Id);
            modelBuilder.Entity<Fournisseur>().Property(f => f.Nom).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Fournisseur>().Property(f => f.Telephone).HasMaxLength(20);
            modelBuilder.Entity<Fournisseur>().Property(f => f.Adresse).HasMaxLength(200);

            modelBuilder.Entity<Article>().ToTable("articles");
            modelBuilder.Entity<Article>().HasKey(a => a.Id);
            modelBuilder.Entity<Article>().Property(a => a.Libelle).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Article>().Property(a => a.PrixUnitaire).IsRequired();

            modelBuilder.Entity<Approvisionnement>().ToTable("approvisionnements");
            modelBuilder.Entity<Approvisionnement>().HasKey(a => a.Id);
            modelBuilder.Entity<Approvisionnement>()
                        .HasOne(a => a.Fournisseur)
                        .WithMany()
                        .HasForeignKey(a => a.FournisseurId);

            modelBuilder.Entity<ApprovisionnementDetail>().ToTable("approvisionnement_details");
            modelBuilder.Entity<ApprovisionnementDetail>().HasKey(d => d.Id);
            modelBuilder.Entity<ApprovisionnementDetail>()
                        .HasOne(d => d.Approvisionnement)
                        .WithMany(a => a.Details)
                        .HasForeignKey(d => d.ApprovisionnementId);
            modelBuilder.Entity<ApprovisionnementDetail>()
                        .HasOne(d => d.Article)
                        .WithMany()
                        .HasForeignKey(d => d.ArticleId);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
            optionsBuilder.UseMySql(
                "Server=localhost;Port=3306;Database=GesApprv;User=root;Password=;",
                new MySqlServerVersion(new Version(9, 1, 0))
            );
        }
    }
}
