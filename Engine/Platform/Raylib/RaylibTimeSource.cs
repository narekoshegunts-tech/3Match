using Engine.Platform.Contracts;

namespace Engine.Platform.Raylib;

internal sealed class RaylibTimeSource: ITimeSource
{
    public float DeltaTime => Raylib_cs.Raylib.GetFrameTime();
}