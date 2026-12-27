using Engine.Core;
using Engine.Scenes.Management;
using Engine.Scheduling.Operations;

namespace Engine.Scheduling;

public static class Scheduler
{
    private static SceneContext? _context;

    private static FrameScheduler Current =>
        _context?.ActiveScene?.Scheduler
        ?? throw new InvalidOperationException(
            "There is no active scene.");

    internal static void Initialize(SceneContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (_context is not null)
        {
            throw new InvalidOperationException(
                "Scheduler is already initialized.");
        }

        _context = context;
    }

    internal static void Reset()
    {
        _context = null;
    }

    public static Task NextFrame(
        CancellationToken cancellationToken = default)
    {
        var scheduler = Current;

        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled(cancellationToken);

        return scheduler.Add(
            new NextFrameOperation(
                Time.FrameCount,
                cancellationToken));
    }

    public static Task Delay(
        float duration,
        CancellationToken cancellationToken = default)
    {
        if (!float.IsFinite(duration) || duration < 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(duration));
        }

        var scheduler = Current;

        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled(cancellationToken);

        return scheduler.Add(
            new DelayOperation(
                duration,
                Time.FrameCount,
                cancellationToken));
    }

    public static Task WaitUntil(
        Func<bool> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var scheduler = Current;

        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled(cancellationToken);

        return scheduler.Add(
            new WaitUntilOperation(
                predicate,
                cancellationToken));
    }
}