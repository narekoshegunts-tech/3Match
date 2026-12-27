namespace Engine.Infrastructure.Collections;

internal sealed class DenseSet<T> where T : class
{
    private readonly List<T> _items = new();

    private readonly Dictionary<T, int> _indices =
        new(ReferenceEqualityComparer.Instance);

    public IReadOnlyList<T> Items { get; }

    public DenseSet()
    {
        Items = _items.AsReadOnly();
    }

    public bool Add(T item)
    {
        if (!_indices.TryAdd(item, _items.Count))
            return false;

        _items.Add(item);
        return true;
    }

    public bool Remove(T item)
    {
        if (!_indices.Remove(item, out int index))
            return false;

        int last = _items.Count - 1;

        if (index != last)
        {
            T moved = _items[last];

            _items[index] = moved;
            _indices[moved] = index;
        }

        _items.RemoveAt(last);

        return true;
    }

    public void Clear()
    {
        while (_items.Count > 0)
            Remove(_items[^1]);
    }
}