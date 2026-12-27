namespace Engine.Platform.Contracts;

public interface IWindow: IDisposable
{
    bool ShouldClose { get; }
}