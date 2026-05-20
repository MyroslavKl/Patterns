using CarSharing.Models;

namespace CarSharing.Repositories;

public interface ICarRepository
{
    Car? FindById(int id);
    List<Car> FindAvailable();
    List<Car> FindAll();
    void Save(Car car);
}
