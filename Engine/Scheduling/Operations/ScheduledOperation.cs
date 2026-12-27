namespace Engine.Scheduling.Operations;

internal abstract class ScheduledOperation
{
    private readonly TaskCompletionSource _completion =
        new();

    private readonly CancellationToken _cancellationToken;

    public Task Task => _completion.Task;

    public bool IsCompleted => Task.IsCompleted;

    protected ScheduledOperation(
        CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
    }

    public void Tick(float deltaTime, ulong frameCount)
    {
        if (IsCompleted)
            return;

        if (_cancellationToken.IsCancellationRequested)
        {
            _completion.TrySetCanceled(
                _cancellationToken);

            return;
        }

        bool ready;

        try
        {
            ready = IsReady(deltaTime, frameCount);
        }
        catch (Exception exception)
        {
            _completion.TrySetException(exception);
            return;
        }

        if (ready)
            _completion.TrySetResult();
    }

    public void Cancel()
    {
        _completion.TrySetCanceled();
    }

    protected abstract bool IsReady(
        float deltaTime,
        ulong frameCount);
}