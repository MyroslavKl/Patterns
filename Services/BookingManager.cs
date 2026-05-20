using CarSharing.Repositories;

namespace CarSharing.Services;

public sealed class BookingManager
{
    private static readonly Lazy<BookingManager> _lazy =
        new(() => new BookingManager());

    private readonly BookingService _service;

    private BookingManager()
    {
        var carRepo = new CarRepository();
        var bookingRepo = new BookingRepository();
        _service = new BookingService(bookingRepo, carRepo);
    }

    public static BookingManager GetInstance() => _lazy.Value;

    public BookingService Service => _service;
}
