using Engine.Objects;
using Engine.Rendering;
using Engine.Rendering.Sprites;
using Game.Gameplay.Tiles;

namespace Game.Presentation.Tiles;

public sealed class TileViewFactory
{
    private readonly GameObjectFactory _objects;
    private readonly ClipRegion _clipRegion;

    public TileViewFactory(
        GameObjectFactory objects,
        ClipRegion clipRegion)
    {
        _objects = objects;
        _clipRegion = clipRegion;
    }

    public TileView Create(
        Tile tile,
        TileAppearance appearance)
    {
        var gameObject = _objects.Create(
            $"Tile_{tile.Type}");

        var renderer = new SpriteRenderer
        {
            SortingOrder = 1,
            ClipRegion = _clipRegion
        };

        gameObject.AddComponent(renderer);

        var view = new TileView(
            tile,
            gameObject,
            renderer);

        view.SetAppearance(appearance);

        return view;
    }
}