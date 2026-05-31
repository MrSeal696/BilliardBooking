using BilliardBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BilliardBooking.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<BilliardTable> Tables => Set<BilliardTable>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<BilliardTable>()
            .Property(t => t.PricePerHour)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Booking>()
            .Property(b => b.TotalPrice)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<BilliardTable>().HasData(
            new BilliardTable { Id = 1, Name = "Стол №1", Type = "Русский", PricePerHour = 800m },
            new BilliardTable { Id = 2, Name = "Стол №2", Type = "Русский", PricePerHour = 800m },
            new BilliardTable { Id = 3, Name = "Стол №3", Type = "Пул", PricePerHour = 600m },
            new BilliardTable { Id = 4, Name = "Стол №4", Type = "Снукер", PricePerHour = 1000m }
        );
    }
}