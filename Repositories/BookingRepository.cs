using CarSharing.Models;

namespace CarSharing.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly List<Booking> _store = new();

    public Booking? FindById(int id) =>
        _store.FirstOrDefault(b => b.Id == id);

    public List<Booking> FindByUserId(int userId) =>
        _store.Where(b => b.UserId == userId).ToList();

    public List<Booking> FindAll() => _store.ToList();

    public void Save(Booking booking)
    {
        _store.RemoveAll(b => b.Id == booking.Id);
        _store.Add(booking);
    }

    public void Delete(int id) => _store.RemoveAll(b => b.Id == id);
}
