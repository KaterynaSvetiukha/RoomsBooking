namespace RoomsBooking.Exceptions;

public class RoomNotFoundException : Exception
{
    public RoomNotFoundException(Guid id)
        : base($"Зал із ID '{id}' не знайдено.") { }
}
