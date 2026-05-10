using Microsoft.EntityFrameworkCore;
using TeamService.Models;

namespace TeamService.Data;

/// <summary>
/// DbContext class for the application, responsible for managing database connections and providing access to the Teams table
/// </summary>
/// <param name="options"></param>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// DbSet representing the teams table in the database
    /// </summary>
    public DbSet<Team> Teams { get; set; }
    
    /// <summary>
    /// Rules for when the team model is created
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>(entity =>
        {
            entity.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(t => t.ShortName)
                .IsRequired()
                .HasMaxLength(5);

            entity.Property(t => t.Stadium)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(t => t.League)
                .HasConversion<string>()
                .IsRequired();
        });
    }
}