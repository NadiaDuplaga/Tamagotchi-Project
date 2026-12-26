namespace TamagotchiProject;

public class Inventory<T> where T : Item
{
    private readonly List<T> _items = new List<T>();
    private readonly int _capacity;
    
    public IReadOnlyList<T> Items => _items;
    public bool IsEmpty => _items.Count == 0;
    public bool IsFull => _items.Count >= _capacity;
    
    public Inventory(int capacity)
    {
        _capacity = capacity;
    }

    public void Add(T item)
    {
        if (IsFull)
        {
            throw new InvalidOperationException("Brak miejsca w ekwipunku");
        }
        _items.Add(item);
    }
    
    public void Remoeve(T item)
    {
        _items.Remove(item);
    }
}