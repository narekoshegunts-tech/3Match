using Engine.Infrastructure;
using Engine.Objects.Lifecycle;
using Engine.Platform.Contracts;

namespace Engine.Scenes.Management;

internal sealed class SceneLoader
{
    private readonly SceneContext _context;

    private readonly LifecycleSystem _lifecycleSystem;
    private readonly ISpriteGraphics _graphics;

    public SceneLoader(
        SceneContext context,
        LifecycleSystem lifecycleSystem,
        ISpriteGraphics graphics)
    {
        _context = context;
        _lifecycleSystem = lifecycleSystem;
        _graphics = graphics;
    }

    public void Load(
        Scene scene,
        ISceneTransition transition)
    {
        scene.Initialize(transition, _graphics);

        _context.SetActiveScene(scene);

        scene.OnLoad();
    }

    public void UnLoad()
    {
        var scene = _context.ActiveScene;

        if (scene is null)
            return;

        Cleanup.Run(
            scene.CancelLifetime,
            scene.Scheduler.Shutdown,
            scene.Tweens.Shutdown,
            scene.Registry.DestroyAll,
            () => _lifecycleSystem.ProcessDestruction(
                scene.Registry),
            scene.Behaviours.DiscardPending,
            scene.OnUnload,
            scene.ReleaseAssets,
            scene.DisposeLifetime,
            _context.Clear);
    }
}