using Engine.Objects.Components;

namespace Engine.Objects.Events;

internal sealed class GameObjectEvents
{
    public event Action<GameObject>? ObjectDestroyed;

    public event Action<Component>? ComponentAdded;

    public event Action<Component>? ComponentDestroyed;

    public event Action<GameObject>? HierarchyActivationChanged;

    public event Action<GameObject>? DestructionCompleted;

    public void NotifyObjectDestroyed(GameObject gameObject)
    {
        ObjectDestroyed?.Invoke(gameObject);
    }

    public void NotifyComponentAdded(Component component)
    {
        ComponentAdded?.Invoke(component);
    }

    public void NotifyComponentDestroyed(Component component)
    {
        ComponentDestroyed?.Invoke(component);
    }

    public void NotifyHierarchyActivationChanged(
        GameObject gameObject)
    {
        HierarchyActivationChanged?.Invoke(gameObject);
    }

    public void NotifyDestructionCompleted(
        GameObject gameObject)
    {
        DestructionCompleted?.Invoke(gameObject);
    }
}