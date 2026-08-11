using RoomsBooking.Models;

namespace RoomsBooking.Responses;

public class PriceBreakdownItem
{
    public string Zone { get; set; } = string.Empty;
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public double Hours { get; set; }
    public decimal Rate { get; set; }
    public decimal Multiplier { get; set; }
    public decimal Cost { get; set; }
}

public class BookingResponse
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public double DurationHours { get; set; }
    public List<string> Services { get; set; } = new();
    public decimal RoomCost { get; set; }
    public decimal ServicesCost { get; set; }
    public decimal TotalCost { get; set; }
    public BookingStatus Status { get; set; }
    public List<PriceBreakdownItem> Breakdown { get; set; } = new();
}
