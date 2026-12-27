using Engine.Core.Bootstrap;
using Engine.Scenes;

namespace Engine.Core;

public sealed class Application
{
    private readonly ApplicationSettings _settings;

    public Application(ApplicationSettings settings)
    {
        _settings = settings;
    }

    public void Run(Scene initialScene)
    {
        using var window =
            EngineComposition.CreateWindow(_settings);

        var gameLoop = EngineComposition.CreateGameLoop(
            window,
            _settings);

        gameLoop.Run(initialScene);
    }
}