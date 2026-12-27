using System.Numerics;
using Engine.Assets;
using Engine.Objects;
using Engine.Rendering;
using Engine.Rendering.Sprites;


namespace Game.Presentation.Bonuses;

public sealed class DestroyerViewFactory
{
    private readonly GameObjectFactory _objects;
    private readonly Sprite _sprite;
    private readonly ClipRegion _clipRegion;

    public DestroyerViewFactory(
        GameObjectFactory objects,
        SpriteAssets assets,
        ClipRegion clipRegion)
    {
        _objects = objects;
        _clipRegion = clipRegion;

        _sprite = assets.Load(
            "Assets/Bonuses/white_destroyer_horizontal.png");
    }

    public DestroyerView Create(
        Vector2 position,
        Vector2 direction,
        Color color)
    {
        var gameObject = _objects.Create("Destroyer");

        gameObject.Transform.Position = position;

        gameObject.Transform.LocalRotation =
            MathF.Atan2(direction.Y, direction.X);

        var renderer = new SpriteRenderer
        {
            Sprite = _sprite,
            Tint = color,
            SortingOrder = 2,
            ClipRegion = _clipRegion
        };

        gameObject.AddComponent(renderer);

        return new DestroyerView(gameObject);
    }
}