using Game.Gameplay.Board;
using Game.Gameplay.Tiles;

namespace Game.Gameplay.Gravity;

public readonly record struct TileMovement(
    Tile Tile,
    BoardPosition From,
    BoardPosition To)
{
    public int Distance => Math.Abs(To.Y - From.Y);
}