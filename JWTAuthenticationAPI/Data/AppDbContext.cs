using JWTAuthenticationAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthenticationAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Create unique index on Username
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Seed initial admin user
            // Password: Admin@123 (hashed)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "$2a$11$dummyhashfordemopurposes1234567890", // Will be replaced by actual hash
                    Email = "admin@example.com",
                    Role = "Admin",
                    IsActive = true
                  //  CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
