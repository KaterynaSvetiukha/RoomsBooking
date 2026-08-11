namespace RoomsBooking.Responses.Analytics;

public class RoomStatsResponse
{
    public Guid RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int TotalBookings { get; set; }
    public int ActiveBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public double AverageDurationHours { get; set; }
    public double BookedHours { get; set; }
    public double AvailableHours { get; set; }
    public double OccupancyPercent { get; set; }
}
