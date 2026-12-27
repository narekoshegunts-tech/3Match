namespace Engine.Scheduling.Operations;

internal sealed class DelayOperation
    : ScheduledOperation
{
    private readonly ulong _createdFrame;

    private float _remainingTime;

    public DelayOperation(
        float duration,
        ulong createdFrame,
        CancellationToken cancellationToken)
        : base(cancellationToken)
    {
        if (!float.IsFinite(duration) || duration < 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(duration));
        }

        _remainingTime = duration;
        _createdFrame = createdFrame;
    }

    protected override bool IsReady(
        float deltaTime,
        ulong frameCount)
    {
        if (frameCount == _createdFrame)
            return false;

        _remainingTime -= deltaTime;

        return _remainingTime <= 0f;
    }
}