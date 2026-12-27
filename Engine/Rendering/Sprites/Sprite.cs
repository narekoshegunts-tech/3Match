namespace Engine.Rendering.Sprites;

public abstract class Sprite
{
    public abstract int Width { get; }
    public abstract int Height { get; }
    internal abstract void Release();
}