namespace Game.Gameplay.Board;

public readonly record struct BoardPosition(int X, int Y)
{
    public bool IsAdjacentTo(BoardPosition other)
    {
        return Math.Abs(X - other.X) +
            Math.Abs(Y - other.Y) == 1;
    }
}