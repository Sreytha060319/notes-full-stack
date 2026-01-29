using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Note> Notes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();  // Auto-increment
            
            entity.HasIndex(e => e.Email)
                  .IsUnique();
                  
            entity.HasIndex(e => e.Username)
                  .IsUnique();
                  
            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql("UTC_TIMESTAMP()");
                  
            entity.Property(e => e.Username)
                  .HasMaxLength(50);
                  
            entity.Property(e => e.Email)
                  .HasMaxLength(100);
                  
            entity.Property(e => e.PasswordHash)
                  .HasMaxLength(255);
        });

        // Note configuration
        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();  // Auto-increment
            
            entity.Property(e => e.Title)
                  .HasMaxLength(200);
                  
            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql("UTC_TIMESTAMP()");
                  
            entity.Property(e => e.UpdatedAt)
                  .HasDefaultValueSql("UTC_TIMESTAMP()");
            
            // Relationship
            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}