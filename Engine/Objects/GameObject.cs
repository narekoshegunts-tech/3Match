using Engine.Objects.Components;
using Engine.Objects.Events;
using Engine.Scenes;

namespace Engine.Objects;

public sealed class GameObject
{
    private readonly List<Component> _components = new();

    private readonly SceneIdentity _sceneIdentity;

    internal GameObjectEvents Events { get; } = new();

    public Transform Transform { get; }

    public string Name { get; set; }

    public bool IsActive { get; private set; } = true;

    public bool IsDestroyed { get; private set; }

    public IReadOnlyList<Component> Components { get; }

    public bool IsActiveInHierarchy =>
        IsActive
        && !IsDestroyed
        && (Transform.Parent?.GameObject.IsActiveInHierarchy
            ?? true);

    internal GameObject(
        string name,
        SceneIdentity sceneIdentity)
    {
        Name = name;

        _sceneIdentity = sceneIdentity;

        Components = _components.AsReadOnly();

        Transform = new Transform();

        Transform.Attach(this);

        _components.Add(Transform);
    }

    public T AddComponent<T>(T component)
        where T : Component
    {
        ArgumentNullException.ThrowIfNull(component);

        EnsureAlive();

        if (component is Transform)
        {
            throw new InvalidOperationException(
                "Transform already exists.");
        }

        component.Attach(this);

        _components.Add(component);

        Events.NotifyComponentAdded(component);

        return component;
    }

    public T AddComponent<T>()
        where T : Component, new()
    {
        EnsureAlive();

        return AddComponent(new T());
    }

    public T? GetComponent<T>()
        where T : Component
    {
        foreach (var component in _components)
        {
            if (component is T result)
                return result;
        }

        return null;
    }

    public IEnumerable<T> GetComponents<T>()
        where T : Component
    {
        foreach (var component in _components)
        {
            if (component is T result)
                yield return result;
        }
    }

    public void SetActive(bool active)
    {
        EnsureAlive();

        if (IsActive == active)
            return;

        IsActive = active;

        NotifyHierarchyActivation();
    }

    public void Destroy()
    {
        if (IsDestroyed)
            return;

        IsDestroyed = true;

        while (Transform.Children.Count > 0)
        {
            Transform.Children[^1]
                .GameObject.Destroy();
        }

        Transform.Detach();

        Events.NotifyObjectDestroyed(this);
    }

    internal void NotifyDestroyedComponents()
    {
        try
        {
            foreach (var component in _components)
            {
                Events.NotifyComponentDestroyed(component);
            }
        }
        finally
        {
            Events.NotifyDestructionCompleted(this);
        }
    }

    internal bool SharesScene(GameObject other)
    {
        return ReferenceEquals(
            _sceneIdentity,
            other._sceneIdentity);
    }

    internal void NotifyHierarchyActivation()
    {
        Events.NotifyHierarchyActivationChanged(this);
    }

    private void EnsureAlive()
    {
        if (IsDestroyed)
        {
            throw new InvalidOperationException(
                "GameObject is destroyed.");
        }
    }

    internal bool BelongsTo(SceneIdentity identity)
    {
        return ReferenceEquals(_sceneIdentity, identity);
    }
}