using RoomsBooking.Responses.Analytics;

namespace RoomsBooking.Services.Interfaces;

public interface IAnalyticsService
{
    Task<RevenueResponse> GetRevenueAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<IEnumerable<RoomStatsResponse>> GetRoomStatsAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<PeakHoursResponse> GetPeakHoursAsync(CancellationToken ct = default);
}
