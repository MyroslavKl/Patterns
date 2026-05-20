namespace CarSharing.Composite;

public class CarGroup : IFleetComponent
{
    private readonly List<IFleetComponent> _children = new();

    public string Name { get; }

    public CarGroup(string name) => Name = name;

    public void Add(IFleetComponent component) => _children.Add(component);
    public void Remove(IFleetComponent component) => _children.Remove(component);

    public void Display(int depth = 0)
    {
        string indent = new(' ', depth * 3);
        Console.WriteLine($"{indent}[{Name}]  total={GetTotalCars()}, available={GetAvailableCars()}");
        foreach (var child in _children)
            child.Display(depth + 1);
    }

    public int GetTotalCars() => _children.Sum(c => c.GetTotalCars());
    public int GetAvailableCars() => _children.Sum(c => c.GetAvailableCars());
}
