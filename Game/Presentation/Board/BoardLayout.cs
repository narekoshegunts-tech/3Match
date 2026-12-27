using System.Numerics;
using Game.Gameplay.Board;

namespace Game.Presentation.Board;

public sealed class BoardLayout
{
    public Vector2 Origin { get; }
    public float CellSize { get; }

    public BoardLayout(Vector2 origin, float cellSize)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(cellSize);

        Origin = origin;
        CellSize = cellSize;
    }

    public Vector2 ToWorld(BoardPosition position)
    {
        return Origin + new Vector2(
            (position.X + 0.5f) * CellSize,
            (position.Y + 0.5f) * CellSize);
    }

    public BoardPosition ToBoard(Vector2 position)
    {
        Vector2 local = position - Origin;

        return new BoardPosition(
            (int)MathF.Floor(local.X / CellSize),
            (int)MathF.Floor(local.Y / CellSize));
    }
}