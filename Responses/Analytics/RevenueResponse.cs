namespace RoomsBooking.Responses.Analytics;

public class DailyRevenue
{
    public DateTime Date { get; set; }
    public int BookingsCount { get; set; }
    public decimal Revenue { get; set; }
}

public class RevenueResponse
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageRevenuePerDay { get; set; }
    public List<DailyRevenue> ByDay { get; set; } = new();
}
