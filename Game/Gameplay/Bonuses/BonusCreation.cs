using Game.Gameplay.Tiles;

namespace Game.Gameplay.Bonuses;

public readonly record struct BonusCreation(
    Tile Tile,
    BonusType Bonus);