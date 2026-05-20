using CarSharing.Models;

namespace CarSharing.Repositories;

public class CarRepository : ICarRepository
{
    private readonly List<Car> _store = new();

    public Car? FindById(int id) =>
        _store.FirstOrDefault(c => c.Id == id);

    public List<Car> FindAvailable() =>
        _store.Where(c => c.IsAvailable()).ToList();

    public List<Car> FindAll() => _store.ToList();

    public void Save(Car car)
    {
        _store.RemoveAll(c => c.Id == car.Id);
        _store.Add(car);
    }
}
