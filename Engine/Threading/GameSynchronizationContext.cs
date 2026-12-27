namespace Engine.Threading;

internal sealed class GameSynchronizationContext
    : SynchronizationContext
{
    private readonly int _threadId =
        Environment.CurrentManagedThreadId;

    private readonly object _syncRoot = new();

    private Queue<WorkItem> _pending = new();

    private Queue<WorkItem> _executing = new();

    private bool _isExecuting;

    public override void Post(
        SendOrPostCallback callback,
        object? state)
    {
        ArgumentNullException.ThrowIfNull(callback);

        lock (_syncRoot)
        {
            _pending.Enqueue(
                new WorkItem(callback, state));
        }
    }

    public override void Send(
        SendOrPostCallback callback,
        object? state)
    {
        ArgumentNullException.ThrowIfNull(callback);

        EnsureGameThread();

        callback(state);
    }

    public override SynchronizationContext CreateCopy()
    {
        return this;
    }

    public void ExecutePending()
    {
        EnsureGameThread();

        if (_isExecuting)
        {
            throw new InvalidOperationException(
                "Context is already executing.");
        }

        _isExecuting = true;

        try
        {
            if (_executing.Count == 0)
            {
                lock (_syncRoot)
                {
                    (_pending, _executing) =
                        (_executing, _pending);
                }
            }

            while (_executing.TryDequeue(out var item))
            {
                item.Callback(item.State);
            }
        }
        finally
        {
            _isExecuting = false;
        }
    }

    private void EnsureGameThread()
    {
        if (Environment.CurrentManagedThreadId != _threadId)
        {
            throw new InvalidOperationException(
                "Operation must execute on the game thread.");
        }
    }

    private readonly record struct WorkItem(
        SendOrPostCallback Callback,
        object? State);
}