namespace RoomsBooking.Exceptions;

public class BookingConflictException : Exception
{
    public BookingConflictException(DateTime start, DateTime end)
        : base($"Зал вже заброньовано на період з {start:dd.MM.yyyy HH:mm} до {end:dd.MM.yyyy HH:mm}.") { }
}
