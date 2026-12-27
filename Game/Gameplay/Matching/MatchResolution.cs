using Game.Gameplay.Board;
using Game.Gameplay.Bonuses;
using Game.Gameplay.Tiles;

namespace Game.Gameplay.Matching;

public sealed class MatchResolution
{
    public IReadOnlyList<Tile> TilesToRemove { get; }

    public IReadOnlyList<BonusCreation> BonusesToCreate { get; }

    public bool HasChanges =>
        TilesToRemove.Count > 0 ||
        BonusesToCreate.Count > 0;

    internal MatchResolution(
        IReadOnlyList<Tile> tilesToRemove,
        IReadOnlyList<BonusCreation> bonusesToCreate)
    {
        TilesToRemove = tilesToRemove;
        BonusesToCreate = bonusesToCreate;
    }
}