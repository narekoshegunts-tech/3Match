using Engine.Infrastructure.Collections;
using Engine.Objects.Components;

namespace Engine.Objects.Registries;

internal sealed class BehaviourRegistry
{
    private readonly PendingQueue<Behaviour> _pendingAwake = new();
    private readonly PendingQueue<Behaviour> _pendingStart = new();

    private readonly DenseSet<Behaviour> _active = new();
    private readonly DenseSet<Behaviour> _activeChanges = new();

    public IReadOnlyList<Behaviour> Active => _active.Items;
    public int AwakeCount => _pendingAwake.Count;
    public int StartCount => _pendingStart.Count;

    public void QueueAwake(Behaviour behaviour) =>
        _pendingAwake.Enqueue(behaviour);

    public bool TryTakeAwake(out Behaviour behaviour) =>
        _pendingAwake.TryDequeue(out behaviour);

    public void QueueStart(Behaviour behaviour) =>
        _pendingStart.Enqueue(behaviour);

    public bool TryTakeStart(out Behaviour behaviour) =>
        _pendingStart.TryDequeue(out behaviour);

    public void QueueActiveChange(Behaviour behaviour) =>
        _activeChanges.Add(behaviour);

    public void CommitActiveChanges()
    {
        var changes = _activeChanges.Items;

        for (int i = 0; i < changes.Count; i++)
        {
            var behaviour = changes[i];

            if (behaviour.CanUpdate)
                _active.Add(behaviour);
            else
                _active.Remove(behaviour);
        }

        _activeChanges.Clear();
    }
    
    public void Remove(Behaviour behaviour)
    {
        _active.Remove(behaviour);
        _activeChanges.Remove(behaviour);
    }

    public void DiscardPending()
    {
        _pendingAwake.Clear();
        _pendingStart.Clear();
        _activeChanges.Clear();
    }
}