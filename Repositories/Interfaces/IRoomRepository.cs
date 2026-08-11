using RoomsBooking.Models;

namespace RoomsBooking.Repositories.Interfaces;

public interface IRoomRepository
{
    Task<IEnumerable<Room>> GetAllAsync(CancellationToken ct = default);
    Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Room> AddAsync(Room room, CancellationToken ct = default);
    Task<Room> UpdateAsync(Room room, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
