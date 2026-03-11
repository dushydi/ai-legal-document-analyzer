using LegalDocumentAnalyzer.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LegalDocumentAnalyzer.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Document> Documents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Document>(entity =>
            {
                entity.ToTable("documents");

                entity.HasKey(d => d.Id);

                entity.Property(d => d.OriginalFileName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(d => d.StoredFileName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(d => d.FilePath)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(d => d.FileType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(d => d.Status)
                    .IsRequired()
                    .HasMaxLength(50);
            });
        }
    }
}