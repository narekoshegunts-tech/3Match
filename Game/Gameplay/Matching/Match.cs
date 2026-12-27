using Game.Gameplay.Board;
using Game.Gameplay.Tiles;

namespace Game.Gameplay.Matching;

public sealed class Match
{
    public TileType Type { get; }
    public MatchDirection Direction { get; }
    public IReadOnlyList<BoardPosition> Positions { get; }

    public int Length => Positions.Count;

    internal Match(
        TileType type,
        MatchDirection direction,
        IReadOnlyList<BoardPosition> positions)
    {
        Type = type;
        Direction = direction;
        Positions = positions;
    }
}