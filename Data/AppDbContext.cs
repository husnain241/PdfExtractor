using Microsoft.EntityFrameworkCore;
using PdfExtractor.API.Models;

namespace PdfExtractor.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<PdfDocument> PdfDocuments { get; set; }
        public DbSet<ExtractedRecord> ExtractedRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // PdfDocument configuration
            modelBuilder.Entity<PdfDocument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(500);
                entity.Property(e => e.StoredFileName).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ContentType).HasMaxLength(100);
                entity.Property(e => e.CreatedBy).HasMaxLength(200);
                entity.Property(e => e.Status).HasConversion<int>();
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ExtractedRecord configuration
            modelBuilder.Entity<ExtractedRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(500);
                entity.Property(e => e.Email).HasMaxLength(500);
                entity.Property(e => e.Phone).HasMaxLength(100);
                entity.Property(e => e.Experience).HasMaxLength(500);
                entity.HasQueryFilter(e => !e.IsDeleted);

                // Relationship: one PdfDocument → one ExtractedRecord
                entity.HasOne(e => e.PdfDocument)
                      .WithOne(p => p.ExtractedRecord)
                      .HasForeignKey<ExtractedRecord>(e => e.PdfDocumentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
