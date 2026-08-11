namespace RoomsBooking.Responses.Analytics;

public class HourlyLoad
{
    public int Hour { get; set; }
    public string Label { get; set; } = string.Empty;
    public int BookingsCount { get; set; }
    public double TotalHoursBooked { get; set; }
}

public class PeakHoursResponse
{
    public List<HourlyLoad> Hours { get; set; } = new();
    public int PeakHour { get; set; }
    public string PeakHourLabel { get; set; } = string.Empty;
}
