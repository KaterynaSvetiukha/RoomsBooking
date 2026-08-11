using RoomsBooking.Models;
using RoomsBooking.Repositories.Interfaces;
using RoomsBooking.Responses.Analytics;
using RoomsBooking.Services.Interfaces;

namespace RoomsBooking.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IBookingRepository _bookings;
    private readonly IRoomRepository _rooms;

    public AnalyticsService(IBookingRepository bookings, IRoomRepository rooms)
    {
        _bookings = bookings;
        _rooms = rooms;
    }

    public async Task<RevenueResponse> GetRevenueAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        var bookings = (await _bookings.GetByDateRangeAsync(from, to, ct))
            .Where(b => b.Status == BookingStatus.Active)
            .ToList();

        var totalDays = Math.Max(1, (to - from).TotalDays);

        var byDay = bookings
            .GroupBy(b => b.StartTime.Date)
            .Select(g => new DailyRevenue
            {
                Date = g.Key,
                BookingsCount = g.Count(),
                Revenue = g.Sum(b => b.TotalCost)
            })
            .OrderBy(d => d.Date)
            .ToList();

        return new RevenueResponse
        {
            From = from,
            To = to,
            TotalBookings = bookings.Count,
            TotalRevenue = bookings.Sum(b => b.TotalCost),
            AverageRevenuePerDay = Math.Round(
                bookings.Sum(b => b.TotalCost) / (decimal)totalDays, 2),
            ByDay = byDay
        };
    }

    public async Task<IEnumerable<RoomStatsResponse>> GetRoomStatsAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        var allBookings = (await _bookings.GetAllAsync(ct)).ToList();
        var allRooms = (await _rooms.GetAllAsync(ct)).ToList();

        var totalAvailableHours = Math.Max(1, (to - from).TotalDays) * 17; // 06:00–23:00 = 17 годин в день

        return allRooms.Select(room =>
        {
            var roomBookings = allBookings.Where(b => b.RoomId == room.Id).ToList();

            var activeInPeriod = roomBookings
                .Where(b => b.Status == BookingStatus.Active
                         && b.StartTime >= from
                         && b.StartTime < to)
                .ToList();

            var bookedHours = activeInPeriod
                .Sum(b => (b.EndTime - b.StartTime).TotalHours);

            return new RoomStatsResponse
            {
                RoomId = room.Id,
                RoomName = room.Name,
                Capacity = room.Capacity,
                TotalBookings = roomBookings.Count,
                ActiveBookings = roomBookings.Count(b => b.Status == BookingStatus.Active),
                TotalRevenue = activeInPeriod.Sum(b => b.TotalCost),
                AverageDurationHours = activeInPeriod.Any()
                    ? Math.Round(activeInPeriod.Average(
                        b => (b.EndTime - b.StartTime).TotalHours), 2)
                    : 0,
                BookedHours = Math.Round(bookedHours, 2),
                AvailableHours = Math.Round(totalAvailableHours, 2),
                OccupancyPercent = totalAvailableHours > 0
                    ? Math.Round(bookedHours / totalAvailableHours * 100, 2)
                    : 0
            };
        });
    }

    public async Task<PeakHoursResponse> GetPeakHoursAsync(CancellationToken ct = default)
    {
        var activeBookings = (await _bookings.GetAllAsync(ct))
            .Where(b => b.Status == BookingStatus.Active)
            .ToList();

        var hourlyLoad = Enumerable.Range(6, 17).Select(hour =>
        {
            var slotStartDateTime = new DateTime(1, 1, 1, hour, 0, 0);
            var slotEndDateTime = new DateTime(1, 1, 1, hour + 1, 0, 0);

            var overlapping = activeBookings.Where(b =>
            {
                var bStart = new DateTime(1, 1, 1, b.StartTime.Hour, b.StartTime.Minute, b.StartTime.Second);
                var bEnd = new DateTime(1, 1, 1, b.EndTime.Hour, b.EndTime.Minute, b.EndTime.Second);
                return bStart < slotEndDateTime && bEnd > slotStartDateTime;
            }).ToList();

            double totalHoursBooked = 0;
            foreach (var b in overlapping)
            {
                var bStart = new DateTime(1, 1, 1, b.StartTime.Hour, b.StartTime.Minute, b.StartTime.Second);
                var bEnd = new DateTime(1, 1, 1, b.EndTime.Hour, b.EndTime.Minute, b.EndTime.Second);

                var intersectStart = bStart > slotStartDateTime ? bStart : slotStartDateTime;
                var intersectEnd = bEnd < slotEndDateTime ? bEnd : slotEndDateTime;
                if (intersectStart < intersectEnd)
                {
                    totalHoursBooked += (intersectEnd - intersectStart).TotalHours;
                }
            }

            return new HourlyLoad
            {
                Hour = hour,
                Label = $"{hour:D2}:00–{hour + 1:D2}:00",
                BookingsCount = overlapping.Count,
                TotalHoursBooked = Math.Round(totalHoursBooked, 2)
            };
        }).ToList();

        var peak = hourlyLoad.MaxBy(h => h.BookingsCount) ?? hourlyLoad.First();

        return new PeakHoursResponse
        {
            Hours = hourlyLoad,
            PeakHour = peak.Hour,
            PeakHourLabel = peak.Label
        };
    }
}
