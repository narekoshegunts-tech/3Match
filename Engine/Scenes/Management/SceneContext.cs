namespace Engine.Scenes.Management;

internal sealed class SceneContext
{
    public Scene? ActiveScene { get; private set; }
    
    public void SetActiveScene(Scene scene)
    {
        if (ActiveScene != null)
        {
            throw new InvalidOperationException("Scene already active");
        }
        
        ActiveScene = scene;
    }

    public void Clear()
    {
        ActiveScene = null;
    }
}