using Engine.Platform.Contracts;
using Engine.Rendering.Sprites;

namespace Engine.Assets;

public sealed class SpriteAssets
{
    private readonly ISpriteGraphics _graphics;

    private readonly Dictionary<string, Sprite> _sprites =
        new(StringComparer.Ordinal);

    private bool _released;

    internal SpriteAssets(ISpriteGraphics graphics)
    {
        _graphics = graphics;
    }

    public Sprite Load(string path)
    {
        if (_released)
        {
            throw new ObjectDisposedException(
                nameof(SpriteAssets));
        }

        string fullPath = Path.GetFullPath(
            path,
            AppContext.BaseDirectory);

        if (_sprites.TryGetValue(fullPath, out var sprite))
            return sprite;

        sprite = _graphics.Load(fullPath);

        _sprites.Add(fullPath, sprite);

        return sprite;
    }

    internal void Release()
    {
        if (_released)
            return;

        _released = true;

        foreach (var sprite in _sprites.Values)
        {
            sprite.Release();
        }

        _sprites.Clear();
    }
}