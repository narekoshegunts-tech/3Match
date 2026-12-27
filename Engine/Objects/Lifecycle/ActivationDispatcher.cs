using Engine.Infrastructure.Collections;
using Engine.Objects.Components;

namespace Engine.Objects.Lifecycle;

internal sealed class ActivationDispatcher
{
    private const int MaxRequestsPerBehaviour = 32;

    private readonly PendingQueue<Behaviour> _pending = new();
    private readonly Dictionary<Behaviour, int> _visits =
        new(ReferenceEqualityComparer.Instance);
    private readonly Action<Behaviour> _apply;
    private bool _dispatching;

    public ActivationDispatcher(Action<Behaviour> apply)
    {
        _apply = apply;
    }

    public void Enqueue(Behaviour behaviour)
    {
        _pending.Enqueue(behaviour);
    }

    public void Drain()
    {
        if (_dispatching || _pending.Count == 0)
            return;

        _dispatching = true;

        try
        {
            while (_pending.TryDequeue(out var behaviour))
            {
                _visits.TryGetValue(behaviour, out int visits);

                if (visits >= MaxRequestsPerBehaviour)
                    throw new InvalidOperationException(
                        "Activation does not converge.");

                _visits[behaviour] = visits + 1;
                _apply(behaviour);
            }
        }
        finally
        {
            _pending.Clear();
            _visits.Clear();
            _dispatching = false;
        }
    }
}