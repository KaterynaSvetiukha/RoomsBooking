namespace RoomsBooking.Models;

public class Service
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;
}
