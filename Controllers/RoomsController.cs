using Microsoft.AspNetCore.Mvc;
using RoomsBooking.Requests;
using RoomsBooking.Responses;
using RoomsBooking.Services.Interfaces;

namespace RoomsBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _rooms;

    public RoomsController(IRoomService rooms) => _rooms = rooms;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RoomResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RoomResponse>>> GetAll(CancellationToken ct)
        => Ok(await _rooms.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoomResponse>> GetById(Guid id, CancellationToken ct)
        => Ok(await _rooms.GetByIdAsync(id, ct));

    [HttpGet("available")]
    [ProducesResponseType(typeof(IEnumerable<RoomResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RoomResponse>>> SearchAvailable(
        [FromQuery] DateTime start,
        [FromQuery] DateTime end,
        [FromQuery] int minCapacity = 1,
        CancellationToken ct = default)
        => Ok(await _rooms.SearchAvailableAsync(start, end, minCapacity, ct));

    [HttpPost]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RoomResponse>> Create(
        [FromBody] CreateRoomRequest request, CancellationToken ct)
    {
        var room = await _rooms.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoomResponse>> Update(
        Guid id, [FromBody] UpdateRoomRequest request, CancellationToken ct)
        => Ok(await _rooms.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _rooms.DeleteAsync(id, ct);
        return NoContent();
    }
}
