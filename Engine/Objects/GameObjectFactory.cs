using Engine.Scenes;

namespace Engine.Objects;

public sealed class GameObjectFactory
{
    private readonly SceneIdentity _sceneIdentity = new();
    
    internal event Action<GameObject>? ObjectCreated;
    

    public GameObject Create(string name = "Game Object")
    {
        var gameObject = new GameObject(name, _sceneIdentity);
        
        ObjectCreated?.Invoke(gameObject);
        
        gameObject.Events.NotifyComponentAdded(gameObject.Transform);
        
        return gameObject;
    }

    internal bool Owns(GameObject gameObject)
    {
        return gameObject.BelongsTo(_sceneIdentity);
    }
}