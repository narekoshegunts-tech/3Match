namespace Engine.Platform.Contracts;

public interface ITimeSource
{
    float DeltaTime { get; }
}