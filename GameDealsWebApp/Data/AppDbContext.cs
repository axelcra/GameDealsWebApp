using GameDealsWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GameDealsWebApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    // creates the database table for the users 
    public DbSet<GameSubmission> GameSubmissions => Set<GameSubmission>();
    // creates the database table for the game submissions
    public DbSet<Review> Reviews => Set<Review>();
    // creates the database table for the reviews

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasMany(u => u.Submissions)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId);
        modelBuilder.Entity<User>().HasData(new User
        {
            UserId = "test-user-1",
            Email = "test@test.com",
            PasswordHash = "$$2a$11$HKQ0cBXoY2hb4UuzPZSk2u39EJ4wyNjI4aBNAD3tWbXvxQmSWMMX6",
            Name = "Test User"
        });
        modelBuilder.Entity<Review>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId);
        modelBuilder.Entity<GameSubmission>()
            .HasOne(s => s.User)
            .WithMany(u => u.Submissions)
            .HasForeignKey(s => s.UserId)
            .IsRequired(false);
    }
    
}