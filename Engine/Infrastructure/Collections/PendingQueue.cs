namespace Engine.Infrastructure.Collections;

internal sealed class PendingQueue<T> where T: class
{
    private readonly Queue<T> _items = new();
    private readonly HashSet<T> _queued =
        new(ReferenceEqualityComparer.Instance);

    public int Count => _items.Count;

    public void Enqueue(T item)
    {
        if (_queued.Add(item))
            _items.Enqueue(item);
    }

    public bool TryDequeue(out T item)
    {
        if (!_items.TryDequeue(out var value))
        {
            item = null!;
            return false;
        }

        _queued.Remove(value);
        item = value;
        return true;
    }

    public void Clear()
    {
        _items.Clear();
        _queued.Clear();
    }
}