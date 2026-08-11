using Microsoft.AspNetCore.Mvc;
using RoomsBooking.Responses.Analytics;
using RoomsBooking.Services.Interfaces;

namespace RoomsBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analytics;

    public AnalyticsController(IAnalyticsService analytics) => _analytics = analytics;

    [HttpGet("revenue")]
    [ProducesResponseType(typeof(RevenueResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<RevenueResponse>> GetRevenue(
        [FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => Ok(await _analytics.GetRevenueAsync(from, to, ct));

    [HttpGet("rooms")]
    [ProducesResponseType(typeof(IEnumerable<RoomStatsResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RoomStatsResponse>>> GetRoomStats(
        [FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => Ok(await _analytics.GetRoomStatsAsync(from, to, ct));

    [HttpGet("peak-hours")]
    [ProducesResponseType(typeof(PeakHoursResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PeakHoursResponse>> GetPeakHours(CancellationToken ct)
        => Ok(await _analytics.GetPeakHoursAsync(ct));
}
