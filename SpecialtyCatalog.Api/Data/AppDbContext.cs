using Microsoft.EntityFrameworkCore;
using SpecialtyCatalog.Api.Models;

namespace SpecialtyCatalog.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Direction> Directions => Set<Direction>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    // Используем отдельную таблицу, чтобы не изменять старый общий чат.
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChatMessage>().ToTable("DiscussionMessages");
    }
}
