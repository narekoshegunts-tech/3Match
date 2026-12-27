using Game.Gameplay.Board;
using Game.Gameplay.Bonuses;

namespace Game.Gameplay.Tiles;

public sealed class Tile
{
    public TileType Type { get; private set; }
    public BonusType Bonus { get; private set; }

    public BoardPosition Position { get; internal set; }

    internal Tile()
    {
    }

    internal void Initialize(
        TileType type,
        BoardPosition position
        )
    {
        Type = type;
        Position = position;
        Bonus = BonusType.None;
    }

    public void SetBonus(BonusType bonus)
    {
        Bonus = bonus;
    }
}