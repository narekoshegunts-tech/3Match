using Engine.Objects.Lifecycle;
using Engine.Platform.Contracts;
using Engine.Platform.Raylib;
using Engine.Platform.Raylib.Graphics;
using Engine.Rendering;
using Engine.Scenes.Management;

namespace Engine.Core.Bootstrap;

internal static class EngineComposition
{
    public static IWindow CreateWindow(
        ApplicationSettings settings)
    {
        return new RaylibWindow(settings);
    }

    public static GameLoop CreateGameLoop(
        IWindow window,
        ApplicationSettings settings)
    {
        var timeSource = new RaylibTimeSource();
        var inputSource = new RaylibInputSource();

        var graphicsContext = new RaylibGraphicsContext(
            settings.BackgroundColor);

        var spriteGraphics = new RaylibSpriteGraphics();
        var uiGraphics = new RaylibUiGraphics();

        var renderSystem = new RenderSystem(
            graphicsContext,
            spriteGraphics,
            uiGraphics);

        var lifecycleSystem = new LifecycleSystem();

        var sceneContext = new SceneContext();

        var sceneLoader = new SceneLoader(
            sceneContext,
            lifecycleSystem,
            spriteGraphics);

        var sceneTransition = new SceneTransition(
            sceneLoader);

        return new GameLoop(
            window,
            timeSource,
            inputSource,
            renderSystem,
            lifecycleSystem,
            sceneContext,
            sceneLoader,
            sceneTransition);
    }
}