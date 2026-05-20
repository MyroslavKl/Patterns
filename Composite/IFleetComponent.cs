namespace CarSharing.Composite;

public interface IFleetComponent
{
    string Name { get; }
    void Display(int depth = 0);
    int GetTotalCars();
    int GetAvailableCars();
}
