using Microsoft.EntityFrameworkCore;
using RoomsBooking.Data;
using RoomsBooking.Models;
using RoomsBooking.Repositories.Interfaces;

namespace RoomsBooking.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly RoomsDbContext _context;

    public RoomRepository(RoomsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Room>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Rooms
            .Include(r => r.Services)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Rooms
            .Include(r => r.Services)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<Room> AddAsync(Room room, CancellationToken ct = default)
    {
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync(ct);
        return room;
    }

    public async Task<Room> UpdateAsync(Room room, CancellationToken ct = default)
    {
        _context.Rooms.Update(room);
        await _context.SaveChangesAsync(ct);
        return room;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var room = await _context.Rooms.FindAsync([id], ct);
        if (room is not null)
        {
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync(ct);
        }
    }
}
