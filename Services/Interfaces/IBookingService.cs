using RoomsBooking.Requests;
using RoomsBooking.Responses;

namespace RoomsBooking.Services.Interfaces;

public interface IBookingService
{
    Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct = default);
    Task<BookingResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<BookingResponse>> GetByRoomIdAsync(Guid roomId, CancellationToken ct = default);
    Task<BookingResponse> CancelAsync(Guid id, CancellationToken ct = default);
}
