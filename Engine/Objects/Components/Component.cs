namespace Engine.Objects.Components;

public abstract class Component
{
    private GameObject? _gameObject;
    public GameObject GameObject => _gameObject ?? throw new InvalidOperationException(
        "Component is not attached to GameObject");
    
    public bool IsAttached => _gameObject is not null;

    internal void Attach(GameObject gameObject)
    {
        ArgumentNullException.ThrowIfNull(gameObject);

        if (IsAttached)
        {
            throw new InvalidOperationException("Component is already attached to GameObject");
        }
        _gameObject = gameObject;
    }
}