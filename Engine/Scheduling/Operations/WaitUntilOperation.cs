namespace Engine.Scheduling.Operations;

internal sealed class WaitUntilOperation
    : ScheduledOperation
{
    private readonly Func<bool> _predicate;

    public WaitUntilOperation(
        Func<bool> predicate,
        CancellationToken cancellationToken)
        : base(cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        _predicate = predicate;
    }

    protected override bool IsReady(
        float deltaTime,
        ulong frameCount)
    {
        return _predicate();
    }
}