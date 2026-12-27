using System.Runtime.CompilerServices;
using Engine.Animation.Easing;
using Engine.Animation.Internal;
using Engine.Objects;

namespace Engine.Animation;

public abstract class TweenHandle
{
    private Action? _onComplete;

    private TaskCompletionSource? _completion;

    private Exception? _exception;

    internal GameObject Owner { get; }

    internal Ease EasingMode { get; private set; } =
        Ease.Linear;

    public TweenState State { get; private set; } =
        TweenState.Running;

    public bool IsRunning =>
        State == TweenState.Running;

    public bool IsCompleted =>
        State == TweenState.Completed;

    public bool IsCancelled =>
        State == TweenState.Cancelled;

    public bool IsFaulted =>
        State == TweenState.Faulted;

    internal TweenHandle(GameObject owner)
    {
        Owner = owner;
    }

    public TweenHandle SetEase(Ease ease)
    {
        if (!Enum.IsDefined(ease))
        {
            throw new ArgumentOutOfRangeException(
                nameof(ease), ease, "Unsupported easing mode.");
        }

        if (IsRunning)
            EasingMode = ease;

        return this;
    }

    public TweenHandle OnComplete(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback);

        if (IsCompleted)
            callback();
        else if (IsRunning)
            _onComplete += callback;

        return this;
    }

    public Task AsTask()
    {
        if (_completion is not null)
            return _completion.Task;

        return State switch
        {
            TweenState.Completed =>
                Task.CompletedTask,

            TweenState.Cancelled =>
                Task.FromCanceled(
                    new CancellationToken(true)),

            TweenState.Faulted =>
                Task.FromException(_exception!),

            _ => CreateCompletionTask()
        };
    }

    public void Cancel()
    {
        if (!IsRunning)
            return;

        State = TweenState.Cancelled;

        _onComplete = null;

        _completion?.TrySetCanceled();
    }

    internal abstract void Tick(float deltaTime);

    protected void Complete()
    {
        if (!IsRunning)
            return;

        State = TweenState.Completed;

        var callback = _onComplete;

        _onComplete = null;

        try
        {
            callback?.Invoke();
        }
        finally
        {
            _completion?.TrySetResult();
        }
    }

    internal void Fail(Exception exception)
    {
        if (!IsRunning)
            return;

        _exception = exception;

        State = TweenState.Faulted;

        _onComplete = null;

        _completion?.TrySetException(exception);
    }

    private Task CreateCompletionTask()
    {
        _completion = new TaskCompletionSource();

        return _completion.Task;
    }

    public TaskAwaiter GetAwaiter()
    {
        return AsTask().GetAwaiter();
    }
}