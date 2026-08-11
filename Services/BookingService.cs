using System.Data;
using Microsoft.EntityFrameworkCore;
using RoomsBooking.Data;
using RoomsBooking.Exceptions;
using RoomsBooking.Models;
using RoomsBooking.Repositories.Interfaces;
using RoomsBooking.Requests;
using RoomsBooking.Responses;
using RoomsBooking.Services.Interfaces;

namespace RoomsBooking.Services;

public class BookingService : IBookingService
{
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly PricingService _pricing;
    private readonly RoomsDbContext _context;

    public BookingService(
        IRoomRepository rooms,
        IBookingRepository bookings,
        PricingService pricing,
        RoomsDbContext context)
    {
        _rooms = rooms;
        _bookings = bookings;
        _pricing = pricing;
        _context = context;
    }

    public async Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct = default)
    {
        var room = await _rooms.GetByIdAsync(request.RoomId, ct)
            ?? throw new RoomNotFoundException(request.RoomId);

        ValidateTime(request.StartTime, request.EndTime);

        var selectedServices = ResolveServices(room, request.ServiceIds);

        using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var hasConflict = await _bookings.HasOverlapAsync(
                request.RoomId, request.StartTime, request.EndTime, ct);

            if (hasConflict)
                throw new BookingConflictException(request.StartTime, request.EndTime);

            var (roomCost, servicesCost, totalCost, breakdown) =
                _pricing.Calculate(room, request.StartTime, request.EndTime, selectedServices);

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                RoomId = request.RoomId,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                ServiceIds = request.ServiceIds,
                TotalCost = totalCost,
                Status = BookingStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            await _bookings.AddAsync(booking, ct);
            await _bookings.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return new BookingResponse
            {
                Id = booking.Id,
                RoomId = room.Id,
                RoomName = room.Name,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                DurationHours = (booking.EndTime - booking.StartTime).TotalHours,
                Services = selectedServices.Select(s => s.Name).ToList(),
                RoomCost = roomCost,
                ServicesCost = servicesCost,
                TotalCost = totalCost,
                Status = booking.Status,
                Breakdown = breakdown
            };
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<BookingResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await _bookings.GetByIdAsync(id, ct)
            ?? throw new BookingNotFoundException(id);
        var room = await _rooms.GetByIdAsync(booking.RoomId, ct);
        return MapToResponse(booking, room);
    }

    public async Task<IEnumerable<BookingResponse>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default)
    {
        var room = await _rooms.GetByIdAsync(roomId, ct)
            ?? throw new RoomNotFoundException(roomId);
        var bookings = await _bookings.GetByRoomIdAsync(roomId, ct);
        return bookings.Select(b => MapToResponse(b, room));
    }

    public async Task<BookingResponse> CancelAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await _context.Bookings.FindAsync([id], ct)
            ?? throw new BookingNotFoundException(id);

        if (booking.Status == BookingStatus.Cancelled)
            throw new InvalidBookingException("Бронювання вже скасовано.");

        if (booking.StartTime <= DateTime.UtcNow)
            throw new InvalidBookingException("Неможливо скасувати бронювання, що вже розпочалось чи минуло.");

        booking.Status = BookingStatus.Cancelled;
        await _context.SaveChangesAsync(ct);

        var room = await _rooms.GetByIdAsync(booking.RoomId, ct);
        return MapToResponse(booking, room);
    }

    private static void ValidateTime(DateTime start, DateTime end)
    {
        if (start >= end)
            throw new InvalidBookingException("Час початку повинен бути раніше часу закінчення.");

        if (start < DateTime.UtcNow)
            throw new InvalidBookingException("Неможливо забронювати зал у минулому.");

        if ((end - start).TotalHours > 24)
            throw new InvalidBookingException("Бронювання не може тривати більше 24 годин.");

        var minAllowed = new TimeSpan(6, 0, 0);
        var maxAllowed = new TimeSpan(23, 0, 0);

        var startTimeOfDay = start.TimeOfDay;
        var endTimeOfDay = end.TimeOfDay;

        if (startTimeOfDay < minAllowed)
            throw new InvalidBookingException("Бронювання не може розпочинатися раніше 06:00.");

        if (endTimeOfDay > maxAllowed && !(endTimeOfDay == TimeSpan.Zero && end.Date > start.Date))
            throw new InvalidBookingException("Бронювання повинно закінчуватися не пізніше 23:00.");
    }

    private static List<Service> ResolveServices(Room room, List<Guid> serviceIds)
    {
        if (serviceIds == null || !serviceIds.Any())
            return new List<Service>();

        var found = room.Services.Where(s => serviceIds.Contains(s.Id)).ToList();
        var missing = serviceIds.Where(id => !room.Services.Any(s => s.Id == id)).ToList();

        if (missing.Any())
            throw new InvalidBookingException($"Послуги не знайдено у цьому залі: {string.Join(", ", missing)}");

        return found;
    }

    private static BookingResponse MapToResponse(Booking booking, Room? room) => new()
    {
        Id = booking.Id,
        RoomId = booking.RoomId,
        RoomName = room?.Name ?? "—",
        StartTime = booking.StartTime,
        EndTime = booking.EndTime,
        DurationHours = (booking.EndTime - booking.StartTime).TotalHours,
        TotalCost = booking.TotalCost,
        Status = booking.Status,
        Services = room?.Services
            .Where(s => booking.ServiceIds.Contains(s.Id))
            .Select(s => s.Name)
            .ToList() ?? []
    };
}
