using RoomsBooking.Exceptions;
using RoomsBooking.Models;
using RoomsBooking.Repositories.Interfaces;
using RoomsBooking.Requests;
using RoomsBooking.Responses;
using RoomsBooking.Services.Interfaces;

namespace RoomsBooking.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;

    public RoomService(IRoomRepository rooms, IBookingRepository bookings)
    {
        _rooms = rooms;
        _bookings = bookings;
    }

    public async Task<IEnumerable<RoomResponse>> GetAllAsync(CancellationToken ct = default)
        => (await _rooms.GetAllAsync(ct)).Select(MapToResponse);

    public async Task<RoomResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var room = await _rooms.GetByIdAsync(id, ct)
            ?? throw new RoomNotFoundException(id);
        return MapToResponse(room);
    }

    public async Task<RoomResponse> CreateAsync(CreateRoomRequest request, CancellationToken ct = default)
    {
        var room = new Room
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Capacity = request.Capacity,
            HourlyRate = request.HourlyRate,
            Services = request.Services.Select(s => new Service
            {
                Id = Guid.NewGuid(),
                Name = s.Name,
                Price = s.Price
            }).ToList()
        };

        await _rooms.AddAsync(room, ct);
        return MapToResponse(room);
    }

    public async Task<RoomResponse> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken ct = default)
    {
        var room = await _rooms.GetByIdAsync(id, ct)
            ?? throw new RoomNotFoundException(id);

        room.Name = request.Name;
        room.Capacity = request.Capacity;
        room.HourlyRate = request.HourlyRate;
        room.Services = request.Services.Select(s => new Service
        {
            Id = Guid.NewGuid(),
            Name = s.Name,
            Price = s.Price,
            RoomId = room.Id
        }).ToList();

        await _rooms.UpdateAsync(room, ct);
        return MapToResponse(room);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        _ = await _rooms.GetByIdAsync(id, ct)
            ?? throw new RoomNotFoundException(id);
        await _rooms.DeleteAsync(id, ct);
    }

    public async Task<IEnumerable<RoomResponse>> SearchAvailableAsync(
        DateTime start, DateTime end, int minCapacity, CancellationToken ct = default)
    {
        var allRooms = await _rooms.GetAllAsync(ct);
        var conflictingRoomIds = (await _bookings.GetAllAsync(ct))
            .Where(b => b.Status == BookingStatus.Active && b.StartTime < end && b.EndTime > start)
            .Select(b => b.RoomId)
            .ToHashSet();

        var available = allRooms.Where(r => r.Capacity >= minCapacity && !conflictingRoomIds.Contains(r.Id));
        return available.Select(MapToResponse);
    }

    private static RoomResponse MapToResponse(Room room) => new()
    {
        Id = room.Id,
        Name = room.Name,
        Capacity = room.Capacity,
        HourlyRate = room.HourlyRate,
        Services = room.Services.Select(s => new ServiceResponse
        {
            Id = s.Id,
            Name = s.Name,
            Price = s.Price
        }).ToList()
    };
}
