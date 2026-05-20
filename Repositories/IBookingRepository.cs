using CarSharing.Models;

namespace CarSharing.Repositories;

public interface IBookingRepository
{
    Booking? FindById(int id);
    List<Booking> FindByUserId(int userId);
    List<Booking> FindAll();
    void Save(Booking booking);
    void Delete(int id);
}
