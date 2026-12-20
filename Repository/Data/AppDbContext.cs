using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Tour> Tours { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=TourBookingDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tour>().HasMany(t => t.Bookings).WithOne(b => b.Tour)
                .HasForeignKey(b => b.TourId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Tour>(e => {
                e.Property(t => t.Name).IsRequired().HasMaxLength(150);
                e.Property(t => t.Destination).IsRequired().HasMaxLength(100);
                e.Property(t => t.Price).HasPrecision(18, 2);
            });
            modelBuilder.Entity<Booking>(e => {
                e.Property(b => b.CustomerName).IsRequired().HasMaxLength(100);
                e.Property(b => b.SeatCount).IsRequired();
                e.Property(b => b.TotalPrice).HasPrecision(18, 2);
                e.Property(b => b.Status).IsRequired();
                e.Property(b => b.CreatedAt).IsRequired();
            });
            modelBuilder.Entity<User>(e =>
            {
                e.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                e.Property(u => u.Email).IsRequired().HasMaxLength(150);
                e.HasIndex(u => u.Email).IsUnique();
            });
        }


    }
}
