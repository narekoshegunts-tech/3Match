using Engine.Rendering;

namespace Engine.Platform.Contracts;

public interface IGraphicsContext
{
    void BeginFrame();
    void EndFrame();
    void Clear();
    void BeginClip(ClipRegion region);

    void EndClip();
}