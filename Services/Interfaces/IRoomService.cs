using RoomsBooking.Requests;
using RoomsBooking.Responses;

namespace RoomsBooking.Services.Interfaces;

public interface IRoomService
{
    Task<IEnumerable<RoomResponse>> GetAllAsync(CancellationToken ct = default);
    Task<RoomResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<RoomResponse> CreateAsync(CreateRoomRequest request, CancellationToken ct = default);
    Task<RoomResponse> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<RoomResponse>> SearchAvailableAsync(DateTime start, DateTime end, int minCapacity, CancellationToken ct = default);
}
