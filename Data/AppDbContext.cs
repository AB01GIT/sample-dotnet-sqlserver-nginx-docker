using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SampleItem> SampleItems => Set<SampleItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SampleItem>(entity =>
        {
            entity.ToTable("SampleItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);

            entity.HasData(
                new SampleItem { Id = 1, Name = "Widget A", Description = "A sample widget for demonstration." },
                new SampleItem { Id = 2, Name = "Widget B", Description = "Another sample widget in the database." },
                new SampleItem { Id = 3, Name = "Gadget C", Description = "A third seeded record for the Privacy page." });
        });
    }
}
