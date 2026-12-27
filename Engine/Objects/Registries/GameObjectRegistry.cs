using Engine.Infrastructure.Collections;

namespace Engine.Objects.Registries;

internal sealed class GameObjectRegistry
{
    private readonly DenseSet<GameObject> _objects = new();
    private readonly DenseSet<GameObject> _pendingAddition = new();
    private readonly Queue<GameObject> _pendingRemoval = new();

    private bool _acceptingObjects = true;
    
    public IReadOnlyList<GameObject> Objects => _objects.Items;
    
    public void Observe(GameObject gameObject)
    {
        Register(gameObject);

        gameObject.Events.ObjectDestroyed += Unregister;

        gameObject.Events.DestructionCompleted += StopObserving;
    }
    
    private void StopObserving(GameObject gameObject)
    {
        gameObject.Events.ObjectDestroyed -= Unregister;

        gameObject.Events.DestructionCompleted -= StopObserving;
    }

    private void Register(GameObject gameObject)
    {
        if(!_acceptingObjects)
            throw new InvalidOperationException("Scene is unloading");
        
        _pendingAddition.Add(gameObject);
    }
    private void Unregister(GameObject gameObject)
    {
        _pendingRemoval.Enqueue(gameObject);
    }
    
    public void ProcessAdditions()
    {
        var pending = _pendingAddition.Items;

        for (int i = 0; i < pending.Count; i++)
        {
            var gameObject = pending[i];
            if (!gameObject.IsDestroyed)
                _objects.Add(gameObject);
        }
        
        _pendingAddition.Clear();
    }

    public bool TryTakeRemoval(out GameObject gameObject)
    {
        if (!_pendingRemoval.TryDequeue(out var removed))
        {
            gameObject = null!;
            return false;
        }
        gameObject = removed;
        _objects.Remove(removed);
        _pendingAddition.Remove(removed);
        return true;
    }

    public void DestroyAll()
    {
        _acceptingObjects = false;
        
        foreach (var gameObject in _objects.Items)
        {
            gameObject.Destroy();
        }

        foreach (var gameObject in _pendingAddition.Items)
        {
            gameObject.Destroy();
        }
    }
}