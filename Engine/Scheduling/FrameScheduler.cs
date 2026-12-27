using Engine.Scheduling.Operations;

namespace Engine.Scheduling;

internal sealed class FrameScheduler
{
    private readonly List<ScheduledOperation> _active = new();
    private readonly List<ScheduledOperation> _pending = new();

    private bool _isUpdating;
    private bool _isShutdown;

    public Task Add(ScheduledOperation operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        if (_isShutdown)
        {
            operation.Cancel();
            return operation.Task;
        }

        if (_isUpdating)
            _pending.Add(operation);
        else
            _active.Add(operation);

        return operation.Task;
    }

    public void Tick(float deltaTime, ulong frameCount)
    {
        if (_isShutdown)
            return;

        if (_isUpdating)
        {
            throw new InvalidOperationException(
                "Frame scheduler is already updating.");
        }

        if (!float.IsFinite(deltaTime) || deltaTime < 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(deltaTime));
        }

        _isUpdating = true;

        var readIndex = 0;
        var writeIndex = 0;

        try
        {
            for (; readIndex < _active.Count; readIndex++)
            {
                var operation = _active[readIndex];

                if (operation.IsCompleted)
                    continue;

                operation.Tick(deltaTime, frameCount);

                if (!operation.IsCompleted)
                {
                    _active[writeIndex++] = operation;
                }
            }
        }
        finally
        {
            for (; readIndex < _active.Count; readIndex++)
            {
                var operation = _active[readIndex];

                if (!operation.IsCompleted)
                {
                    _active[writeIndex++] = operation;
                }
            }

            _active.RemoveRange(
                writeIndex,
                _active.Count - writeIndex);

            _active.AddRange(_pending);
            _pending.Clear();

            _isUpdating = false;
        }
    }

    public void Shutdown()
    {
        if (_isShutdown)
            return;

        if (_isUpdating)
        {
            throw new InvalidOperationException(
                "Cannot shut down during scheduler update.");
        }

        _isShutdown = true;

        CancelAll(_active);
        CancelAll(_pending);
    }

    private static void CancelAll(
        List<ScheduledOperation> operations)
    {
        for (var i = 0; i < operations.Count; i++)
        {
            operations[i].Cancel();
        }

        operations.Clear();
    }
}