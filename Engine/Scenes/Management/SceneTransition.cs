namespace Engine.Scenes.Management;

internal sealed class SceneTransition: ISceneTransition
{
    private readonly SceneLoader _sceneLoader;

    private Func<Scene>? _pendingScene;
    private bool _isUnloading;

    public SceneTransition(SceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }
    public void Request<T>() where T : Scene, new()
    {
        if (_isUnloading)
        {
            throw new InvalidOperationException("Can't request a transition during unloading.");
        }
        _pendingScene = () => new T();
    }

    public void ProcessPending()
    {
        if (_pendingScene is null)
        {
            return;
        }

        var factory = _pendingScene;
        _pendingScene = null;

        UnloadCurrent();
        _sceneLoader.Load(factory(), this);
    }

    public void UnloadCurrent()
    {
        _isUnloading = true;

        try
        {
            _sceneLoader.UnLoad();
        }
        finally
        {
            _isUnloading = false;
        }
    }

    public void ShutDown()
    {
        _pendingScene = null;
        UnloadCurrent();
    }
}