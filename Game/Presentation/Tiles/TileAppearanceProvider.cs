using Engine.Assets;
using Engine.Rendering;
using Engine.Rendering.Sprites;
using Game.Gameplay.Bonuses;
using Game.Gameplay.Tiles;

namespace Game.Presentation.Tiles;

public sealed class TileAppearanceProvider
{
    private readonly Dictionary<TileType, Sprite> _sprites;

    private readonly Sprite _lineSprite;
    private readonly Sprite _bombSprite;

    public TileAppearanceProvider(SpriteAssets assets)
    {
        _sprites = new Dictionary<TileType, Sprite>
        {
            [TileType.Circle] =
                assets.Load("Assets/Tiles/circle.png"),

            [TileType.Square] =
                assets.Load("Assets/Tiles/square.png"),

            [TileType.Triangle] =
                assets.Load("Assets/Tiles/triangle.png"),

            [TileType.Diamond] =
                assets.Load("Assets/Tiles/diamond.png"),

            [TileType.Pentagon] =
                assets.Load("Assets/Tiles/pentagon.png")
        };

        _lineSprite = assets.Load(
            "Assets/Bonuses/line.png");

        _bombSprite = assets.Load(
            "Assets/Bonuses/bomb.png");
    }

    public TileAppearance GetAppearance(Tile tile)
    {
        return tile.Bonus switch
        {
            BonusType.None => new TileAppearance(
                _sprites[tile.Type],
                Color.White,
                0f),

            BonusType.HorizontalLine => new TileAppearance(
                _lineSprite,
                TilePalette.GetColor(tile.Type),
                0f),

            BonusType.VerticalLine => new TileAppearance(
                _lineSprite,
                TilePalette.GetColor(tile.Type),
                MathF.PI / 2f),

            BonusType.Bomb => new TileAppearance(
                _bombSprite,
                TilePalette.GetColor(tile.Type),
                0f),

            _ => throw new ArgumentOutOfRangeException(
                nameof(tile.Bonus))
        };
    }
}