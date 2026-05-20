using CarSharing.Models;
using CarSharing.Repositories;
using CarSharing.Strategies;

namespace CarSharing.Services;

public class BookingService
{
    private readonly IBookingRepository _bookingRepo;
    private readonly ICarRepository _carRepo;

    public BookingService(IBookingRepository bookingRepo, ICarRepository carRepo)
    {
        _bookingRepo = bookingRepo;
        _carRepo = carRepo;
    }

    public void AddCar(Car car) => _carRepo.Save(car);

    public List<Car> GetAvailableCars() => _carRepo.FindAvailable();

    public List<Car> GetAllCars() => _carRepo.FindAll();

    public Booking CreateBooking(int userId, int carId, IPricingStrategy strategy)
    {
        var car = _carRepo.FindById(carId)
            ?? throw new InvalidOperationException($"Car #{carId} not found.");
        if (!car.IsAvailable())
            throw new InvalidOperationException($"Car #{carId} is not available (status: {car.Status}).");

        var booking = new Booking(userId, carId);
        booking.SetStrategy(strategy);
        booking.Start();

        car.SetStatus("booked");
        _carRepo.Save(car);
        _bookingRepo.Save(booking);

        Console.WriteLine($"  [BookingService] Created {booking}");
        return booking;
    }

    public void CancelBooking(int bookingId)
    {
        var booking = _bookingRepo.FindById(bookingId)
            ?? throw new InvalidOperationException($"Booking #{bookingId} not found.");
        booking.Cancel();

        FreeCar(booking.CarId);
        _bookingRepo.Save(booking);
        Console.WriteLine($"  [BookingService] Cancelled {booking}");
    }

    public void EndRental(int bookingId, double distanceKm = 60)
    {
        var booking = _bookingRepo.FindById(bookingId)
            ?? throw new InvalidOperationException($"Booking #{bookingId} not found.");
        booking.Finish(distanceKm);

        FreeCar(booking.CarId);
        _bookingRepo.Save(booking);
        Console.WriteLine($"  [BookingService] Ended {booking}");
    }

    public List<Booking> GetAllBookings() => _bookingRepo.FindAll();

    private void FreeCar(int carId)
    {
        var car = _carRepo.FindById(carId);
        if (car == null) return;
        car.SetStatus("available");
        _carRepo.Save(car);
    }
}
