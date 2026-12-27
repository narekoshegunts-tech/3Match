using Engine.Animation.Internal;
using Engine.Assets;
using Engine.Objects;
using Engine.Objects.Lifecycle;
using Engine.Objects.Registries;
using Engine.Platform.Contracts;
using Engine.Rendering.Sprites;
using Engine.Scenes.Management;
using Engine.Scheduling;
using Engine.UI;

namespace Engine.Scenes;

public abstract class Scene
{
    private readonly CancellationTokenSource
        _lifetimeCancellation = new();

    internal GameObjectRegistry Registry { get; }
    internal BehaviourRegistry Behaviours { get; }
    internal BehaviourLifecycle Lifecycle { get; }
    internal SpriteRegistry Sprites { get; }
    internal UiRegistry Ui { get; }
    internal TweenSystem Tweens { get; }
    internal FrameScheduler Scheduler { get; }

    protected GameObjectFactory Objects { get; }

    protected ISceneTransition Transition { get; private set; } = null!;
    protected SpriteAssets Assets { get; private set; } = null!;

    protected CancellationToken LifetimeToken { get; }

    protected Scene()
    {
        LifetimeToken = _lifetimeCancellation.Token;

        Registry = new GameObjectRegistry();
        Behaviours = new BehaviourRegistry();
        Lifecycle = new BehaviourLifecycle(Behaviours);
        Objects = new GameObjectFactory();
        Sprites = new SpriteRegistry();
        Ui = new UiRegistry();
        Tweens = new TweenSystem();
        Scheduler = new FrameScheduler();

        Objects.ObjectCreated += Sprites.Observe;
        Objects.ObjectCreated += Lifecycle.Observe;
        Objects.ObjectCreated += Registry.Observe;
        Objects.ObjectCreated += Ui.Observe;
    }

    internal void Initialize(
        ISceneTransition transition,
        ISpriteGraphics graphics)
    {
        Transition = transition;

        Assets = new SpriteAssets(graphics);
    }

    internal bool Owns(GameObject gameObject)
    {
        return Objects.Owns(gameObject);
    }

    internal void CancelLifetime()
    {
        _lifetimeCancellation.Cancel();
    }

    internal void DisposeLifetime()
    {
        _lifetimeCancellation.Dispose();
    }

    internal void ReleaseAssets()
    {
        Assets.Release();
    }

    public abstract void OnLoad();

    public virtual void OnUnload() {}
}