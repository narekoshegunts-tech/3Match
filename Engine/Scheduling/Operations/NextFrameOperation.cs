namespace Engine.Scheduling.Operations;

internal sealed class NextFrameOperation
    : ScheduledOperation
{
    private readonly ulong _createdFrame;

    public NextFrameOperation(
        ulong createdFrame,
        CancellationToken cancellationToken)
        : base(cancellationToken)
    {
        _createdFrame = createdFrame;
    }

    protected override bool IsReady(
        float deltaTime,
        ulong frameCount)
    {
        return frameCount > _createdFrame;
    }
}