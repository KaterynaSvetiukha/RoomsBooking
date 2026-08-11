using System.ComponentModel.DataAnnotations;

namespace RoomsBooking.Requests;

public class CreateBookingRequest
{
    [Required]
    public Guid RoomId { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    public List<Guid> ServiceIds { get; set; } = new();
}
