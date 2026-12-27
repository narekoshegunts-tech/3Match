using System.Numerics;
using Engine.Animation;
using Engine.Objects;
using Engine.Rendering.Sprites;
using Game.Gameplay.Tiles;

namespace Game.Presentation.Tiles;

public sealed class TileView
{
    private readonly GameObject _gameObject;
    private readonly SpriteRenderer _renderer;

    public Tile Tile { get; }

    public TileView(
        Tile tile,
        GameObject gameObject,
        SpriteRenderer renderer)
    {
        Tile = tile;
        _gameObject = gameObject;
        _renderer = renderer;
    }

    public void SetAppearance(TileAppearance appearance)
    {
        _renderer.Sprite = appearance.Sprite;
        _renderer.Tint = appearance.Tint;

        _gameObject.Transform.LocalRotation =
            appearance.Rotation;
    }

    public void SetPosition(Vector2 position)
    {
        _gameObject.Transform.Position = position;
    }

    public Task MoveToAsync(
        Vector2 position,
        float duration)
    {
        return Tween.MoveTo(
            _gameObject.Transform,
            position,
            duration).AsTask();
    }
    
    public Task AnimateScaleAsync(
        Vector2 scale,
        float duration)
    {
        return Tween.ScaleTo(
            _gameObject.Transform,
            scale,
            duration).AsTask();
    }

    public Task AnimateRemovalAsync(float duration)
    {
        return AnimateScaleAsync(Vector2.Zero, duration);
    }

    public void SetSelected(bool selected)
    {
        _gameObject.Transform.LocalScale =
            selected
                ? new Vector2(1.15f)
                : Vector2.One;
    }

    public void Destroy()
    {
        _gameObject.Destroy();
    }
}