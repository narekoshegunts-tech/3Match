using System.Numerics;

using Engine.Assets;
using Engine.Objects;
using Engine.Rendering;
using Engine.Rendering.Sprites;

namespace Game.Presentation.Bonuses;

public sealed class ExplosionViewFactory
{
    private readonly GameObjectFactory _objects;
    private readonly Sprite _sprite;
    private readonly ClipRegion _clipRegion;

    public ExplosionViewFactory(
        GameObjectFactory objects,
        SpriteAssets assets,
        ClipRegion clipRegion)
    {
        _objects = objects;
        _clipRegion = clipRegion;

        _sprite = assets.Load(
            "Assets/Bonuses/explosion.png");
    }

    public ExplosionView Create(
        Vector2 position,
        Color color)
    {
        var gameObject = _objects.Create("Explosion");

        gameObject.Transform.Position = position;
        gameObject.Transform.LocalScale = Vector2.Zero;

        var renderer = new SpriteRenderer
        {
            Sprite = _sprite,
            Tint = color,
            SortingOrder = 3,
            ClipRegion = _clipRegion
        };

        gameObject.AddComponent(renderer);

        return new ExplosionView(
            gameObject,
            renderer);
    }

    public Vector2 GetScale(float size)
    {
        return new Vector2(
            size / _sprite.Width,
            size / _sprite.Height);
    }
}