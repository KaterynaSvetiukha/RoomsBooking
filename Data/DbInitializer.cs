using Microsoft.EntityFrameworkCore;
using RoomsBooking.Models;

namespace RoomsBooking.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomsDbContext>();

        await context.Database.MigrateAsync();

        if (await context.Rooms.AnyAsync()) return;

        var rooms = new List<Room>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Зал А",
                Capacity = 50,
                HourlyRate = 2000,
                Services =
                [
                    new() { Id = Guid.NewGuid(), Name = "Проєктор", Price = 500 },
                    new() { Id = Guid.NewGuid(), Name = "Wi-Fi", Price = 300 },
                    new() { Id = Guid.NewGuid(), Name = "Звук", Price = 700 }
                ]
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Зал B",
                Capacity = 100,
                HourlyRate = 3500,
                Services =
                [
                    new() { Id = Guid.NewGuid(), Name = "Проєктор", Price = 500 },
                    new() { Id = Guid.NewGuid(), Name = "Wi-Fi", Price = 300 },
                    new() { Id = Guid.NewGuid(), Name = "Звук", Price = 700 }
                ]
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Зал C",
                Capacity = 30,
                HourlyRate = 1500,
                Services =
                [
                    new() { Id = Guid.NewGuid(), Name = "Wi-Fi", Price = 300 },
                    new() { Id = Guid.NewGuid(), Name = "Звук", Price = 700 }
                ]
            }
        };

        context.Rooms.AddRange(rooms);
        await context.SaveChangesAsync();
    }
}
