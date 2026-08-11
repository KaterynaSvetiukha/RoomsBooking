using RoomsBooking.Models;

namespace RoomsBooking.Repositories.Interfaces;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAllAsync(CancellationToken ct = default);
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default);
    Task<bool> HasOverlapAsync(Guid roomId, DateTime start, DateTime end, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<Booking> AddAsync(Booking booking, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
