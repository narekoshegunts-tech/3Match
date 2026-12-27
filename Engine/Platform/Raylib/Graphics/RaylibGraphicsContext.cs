using Engine.Platform.Contracts;
using Engine.Rendering;
using Color = Engine.Rendering.Color;
using RaylibColor = Raylib_cs.Color;

namespace Engine.Platform.Raylib.Graphics;

internal sealed class RaylibGraphicsContext : IGraphicsContext
{
    private readonly RaylibColor _backgroundColor;

    public RaylibGraphicsContext(Color backgroundColor)
    {
        _backgroundColor = new RaylibColor(
            backgroundColor.R,
            backgroundColor.G,
            backgroundColor.B,
            backgroundColor.A);
    }

    public void BeginFrame()
    {
        Raylib_cs.Raylib.BeginDrawing();
    }

    public void EndFrame()
    {
        Raylib_cs.Raylib.EndDrawing();
    }

    public void Clear()
    {
        Raylib_cs.Raylib.ClearBackground(
            _backgroundColor);
    }

    public void BeginClip(ClipRegion region)
    {
        Raylib_cs.Raylib.BeginScissorMode(
            region.X,
            region.Y,
            region.Width,
            region.Height);
    }

    public void EndClip()
    {
        Raylib_cs.Raylib.EndScissorMode();
    }
}