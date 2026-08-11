using Microsoft.EntityFrameworkCore;
using RoomsBooking.Data;
using RoomsBooking.Models;
using RoomsBooking.Repositories.Interfaces;

namespace RoomsBooking.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly RoomsDbContext _context;

    public BookingRepository(RoomsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Booking>> GetAllAsync(CancellationToken ct = default)
        => await _context.Bookings.AsNoTracking().ToListAsync(ct);

    public async Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Bookings.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<IEnumerable<Booking>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default)
        => await _context.Bookings
            .Where(b => b.RoomId == roomId)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<bool> HasOverlapAsync(
        Guid roomId, DateTime start, DateTime end, CancellationToken ct = default)
    {
        return await _context.Bookings.AnyAsync(b =>
            b.RoomId == roomId
            && b.Status == BookingStatus.Active
            && b.StartTime < end
            && b.EndTime > start, ct);
    }

    public async Task<IEnumerable<Booking>> GetByDateRangeAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        return await _context.Bookings
            .Where(b => b.StartTime >= from && b.StartTime < to)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<Booking> AddAsync(Booking booking, CancellationToken ct = default)
    {
        _context.Bookings.Add(booking);
        return booking;
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
