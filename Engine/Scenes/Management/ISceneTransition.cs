namespace Engine.Scenes.Management;

public interface ISceneTransition
{
    void Request<T>() where T : Scene, new();
}