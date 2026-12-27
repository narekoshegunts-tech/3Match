using Engine.Core.Bootstrap;
using Engine.Infrastructure;
using Engine.Objects.Lifecycle;
using Engine.Platform.Contracts;
using Engine.Rendering;
using Engine.Scenes;
using Engine.Scenes.Management;
using Engine.Threading;

namespace Engine.Core;

internal sealed class GameLoop
{
    private readonly IWindow _window;
    private readonly ITimeSource _timeSource;
    private readonly IInputSource _inputSource;
    private readonly RenderSystem _renderSystem;
    private readonly LifecycleSystem _lifecycleSystem;
    
    private readonly SceneContext _sceneContext;
    private readonly SceneLoader _sceneLoader;
    private readonly SceneTransition _sceneTransition;

    public GameLoop(
        IWindow window,
        ITimeSource timeSource,
        IInputSource inputSource,
        RenderSystem renderSystem,
        LifecycleSystem lifecycleSystem,
        SceneContext sceneContext,
        SceneLoader sceneLoader,
        SceneTransition sceneTransition)
    {
        _window = window;
        _timeSource = timeSource;
        _inputSource = inputSource;
        _renderSystem = renderSystem;
        _lifecycleSystem = lifecycleSystem;
        _sceneContext = sceneContext;
        _sceneLoader = sceneLoader;
        _sceneTransition = sceneTransition;
    }
    
    public void Run(Scene initialScene)
    {
        using var runtime = new RuntimeScope(
            _inputSource,
            _sceneContext);

        try
        {
            _sceneLoader.Load(
                initialScene,
                _sceneTransition);

            while (!_window.ShouldClose)
            {
                Tick(runtime.Context);
            }
        }
        finally
        {
            Cleanup.Run(
                _sceneTransition.ShutDown,
                runtime.Context.ExecutePending);
        }
    }

    private void Tick(
        GameSynchronizationContext context)
    {
        Time.Update(_timeSource.DeltaTime);

        _sceneTransition.ProcessPending();

        var scene = _sceneContext.ActiveScene!;

        scene.Scheduler.Tick(
            Time.DeltaTime,
            Time.FrameCount);

        scene.Tweens.Tick(Time.DeltaTime);

        context.ExecutePending();

        _lifecycleSystem.Tick(
            scene.Registry,
            scene.Behaviours,
            scene.Lifecycle);

        _lifecycleSystem.ProcessDestruction(
            scene.Registry);

        _renderSystem.Render(
            scene.Sprites,
            scene.Ui);
    }
}