using Engine.Animation;
using Engine.Infrastructure;
using Engine.Platform.Contracts;
using Engine.Scenes.Management;
using Engine.Scheduling;
using Engine.Threading;

namespace Engine.Core.Bootstrap;

internal sealed class RuntimeScope : IDisposable
{
    private readonly SynchronizationContext? _previousContext;

    private bool _inputInitialized;
    private bool _tweenInitialized;
    private bool _schedulerInitialized;
    private bool _disposed;

    public GameSynchronizationContext Context { get; }

    public RuntimeScope(
        IInputSource inputSource,
        SceneContext sceneContext)
    {
        _previousContext = SynchronizationContext.Current;

        Context = new GameSynchronizationContext();

        try
        {
            Time.Reset();

            SynchronizationContext.SetSynchronizationContext(
                Context);

            Input.Input.Initialize(inputSource);
            _inputInitialized = true;

            Tween.Initialize(sceneContext);
            _tweenInitialized = true;

            Scheduler.Initialize(sceneContext);
            _schedulerInitialized = true;
        }
        catch (Exception initializationException)
        {
            try
            {
                Dispose();
            }
            catch (Exception cleanupException)
            {
                throw new AggregateException(
                    initializationException,
                    cleanupException);
            }

            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        Cleanup.Run(
            ResetScheduler,
            ResetTween,
            ResetInput,
            RestoreContext);
    }

    private void ResetScheduler()
    {
        if (_schedulerInitialized)
            Scheduler.Reset();
    }

    private void ResetTween()
    {
        if (_tweenInitialized)
            Tween.Reset();
    }

    private void ResetInput()
    {
        if (_inputInitialized)
            Input.Input.Reset();
    }

    private void RestoreContext()
    {
        SynchronizationContext.SetSynchronizationContext(
            _previousContext);
    }
}