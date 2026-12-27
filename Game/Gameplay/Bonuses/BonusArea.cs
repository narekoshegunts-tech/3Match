using Game.Gameplay.Board;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Gameplay.Bonuses;

public sealed class BonusArea
{
    private readonly GameBoard _board;

    public BonusArea(GameBoard board)
    {
        _board = board;
    }

    public IReadOnlyList<BoardPosition> GetLine(
        BoardPosition origin,
        BonusType bonus,
        bool positiveDirection)
    {
        int direction = positiveDirection ? 1 : -1;

        BoardPosition offset = bonus switch
        {
            BonusType.HorizontalLine =>
                new BoardPosition(direction, 0),

            BonusType.VerticalLine =>
                new BoardPosition(0, direction),

            _ => throw new ArgumentException(
                "Bonus must be a line.",
                nameof(bonus))
        };

        var positions = new List<BoardPosition>();

        var position = new BoardPosition(
            origin.X + offset.X,
            origin.Y + offset.Y);

        while (_board.Contains(position))
        {
            positions.Add(position);

            position = new BoardPosition(
                position.X + offset.X,
                position.Y + offset.Y);
        }

        return positions;
    }

    public IReadOnlyList<BoardPosition> GetBomb(
        BoardPosition origin)
    {
        var positions = new List<BoardPosition>(8);

        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                if (x == 0 && y == 0)
                    continue;

                var position = new BoardPosition(
                    origin.X + x,
                    origin.Y + y);

                if (_board.Contains(position))
                    positions.Add(position);
            }
        }

        return positions;
    }
}