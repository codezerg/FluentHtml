namespace Codezerg.FluentHtml.Demo;

public record Item(int Id, string Name, bool Done);

// In memory, for the demo.
public class ShoppingList
{
    private readonly object _lock = new();
    private readonly List<Item> _items = new() { new(1, "Milk", false), new(2, "Bread", true), new(3, "Apples", false) };
    private int _nextId = 4;

    public IReadOnlyList<Item> Find(string? filter)
    {
        lock (_lock)
        {
            return string.IsNullOrWhiteSpace(filter)
                ? _items.ToList()
                : _items.Where(i => i.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }

    public void Add(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return;
        lock (_lock)
            _items.Add(new Item(_nextId++, name.Trim(), false));
    }

    public void Toggle(int id)
    {
        lock (_lock)
        {
            var index = _items.FindIndex(i => i.Id == id);
            if (index >= 0)
                _items[index] = _items[index] with { Done = !_items[index].Done };
        }
    }

    public void Remove(int id)
    {
        lock (_lock)
            _items.RemoveAll(i => i.Id == id);
    }
}
