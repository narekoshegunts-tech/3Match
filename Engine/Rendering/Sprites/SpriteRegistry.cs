using Engine.Objects;
using Engine.Objects.Components;

namespace Engine.Rendering.Sprites;

internal sealed class SpriteRegistry
{
    private readonly List<SpriteRenderer> _items = new();

    private bool _dirty;

    public void Observe(GameObject gameObject)
    {
        gameObject.Events.ComponentAdded += Register;

        gameObject.Events.ComponentDestroyed += Remove;

        gameObject.Events.DestructionCompleted +=
            StopObserving;
    }

    private void StopObserving(GameObject gameObject)
    {
        gameObject.Events.ComponentAdded -= Register;

        gameObject.Events.ComponentDestroyed -= Remove;

        gameObject.Events.DestructionCompleted -=
            StopObserving;
    }

    private void Register(Component component)
    {
        if (component is not SpriteRenderer renderer)
            return;

        _items.Add(renderer);

        renderer.OrderChanged += MarkDirty;

        _dirty = true;
    }

    private void Remove(Component component)
    {
        if (component is not SpriteRenderer renderer)
            return;

        renderer.OrderChanged -= MarkDirty;

        _items.Remove(renderer);
    }

    private void MarkDirty()
    {
        _dirty = true;
    }

    public IReadOnlyList<SpriteRenderer> Ordered()
    {
        if (_dirty)
        {
            _items.Sort(static (a, b) =>
                a.SortingOrder.CompareTo(b.SortingOrder));

            _dirty = false;
        }

        return _items;
    }
}