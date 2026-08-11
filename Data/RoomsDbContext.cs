using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RoomsBooking.Models;

namespace RoomsBooking.Data;

public class RoomsDbContext : DbContext
{
    public RoomsDbContext(DbContextOptions<RoomsDbContext> options) : base(options) { }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(r => r.HourlyRate)
                .HasColumnType("decimal(18,2)");

            entity.HasMany(r => r.Services)
                  .WithOne(s => s.Room)
                  .HasForeignKey(s => s.RoomId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
            entity.Property(s => s.Price).HasColumnType("decimal(18,2)");
        });

        var guidListComparer = new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<Guid>>(
            (c1, c2) => c1 != null && c2 != null ? c1.SequenceEqual(c2) : c1 == c2,
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.TotalCost).HasColumnType("decimal(18,2)");

            entity.Property(b => b.ServiceIds)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                      v => JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions?)null) ?? new List<Guid>(),
                      guidListComparer
                  )
                  .HasColumnType("TEXT");

            entity.Property(b => b.Status)
                  .HasConversion<string>()
                  .HasDefaultValue(BookingStatus.Active);

            entity.HasIndex(b => new { b.RoomId, b.StartTime, b.EndTime });
        });
    }
}
