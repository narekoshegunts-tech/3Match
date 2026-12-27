using Engine.Rendering;
using Game.Gameplay.Tiles;

namespace Game.Presentation.Tiles;

public static class TilePalette
{
    public static Color GetColor(TileType type)
    {
        return type switch
        {
            TileType.Circle => new Color(239, 83, 80),

            TileType.Square => new Color(66, 184, 235),

            TileType.Triangle => new Color(76, 175, 112),

            TileType.Diamond => new Color(245, 207, 72),

            TileType.Pentagon => new Color(168, 121, 212),

            _ => throw new ArgumentOutOfRangeException(
                nameof(type))
        };
    }
}