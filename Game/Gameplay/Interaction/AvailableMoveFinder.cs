using Game.Gameplay.Board;
using Game.Gameplay.Tiles;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Gameplay.Interaction;

public sealed class AvailableMoveFinder
{
    public bool HasAvailableMoves(GameBoard board)
    {
        var types = new TileType?[board.Width, board.Height];

        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width; x++)
            {
                var position = new BoardPosition(x, y);

                types[x, y] = board.GetTile(position)?.Type;
            }
        }

        return HasAvailableMoves(types);
    }

    internal bool HasAvailableMoves(TileType?[,] types)
    {
        int width = types.GetLength(0);
        int height = types.GetLength(1);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var position = new BoardPosition(x, y);

                if (x + 1 < width)
                {
                    var right = new BoardPosition(x + 1, y);

                    if (IsValidMove(types, position, right))
                        return true;
                }

                if (y + 1 < height)
                {
                    var bottom = new BoardPosition(x, y + 1);

                    if (IsValidMove(types, position, bottom))
                        return true;
                }
            }
        }

        return false;
    }

    private static bool IsValidMove(
        TileType?[,] types,
        BoardPosition first,
        BoardPosition second)
    {
        var firstType = types[first.X, first.Y];
        var secondType = types[second.X, second.Y];

        if (firstType is null ||
            secondType is null ||
            firstType == secondType)
        {
            return false;
        }

        types[first.X, first.Y] = secondType;
        types[second.X, second.Y] = firstType;

        bool hasMatch =
            HasMatchAt(types, first) ||
            HasMatchAt(types, second);

        types[first.X, first.Y] = firstType;
        types[second.X, second.Y] = secondType;

        return hasMatch;
    }

    private static bool HasMatchAt(
        TileType?[,] types,
        BoardPosition position)
    {
        int horizontal =
            1 +
            CountDirection(types, position, -1, 0) +
            CountDirection(types, position, 1, 0);

        if (horizontal >= 3)
            return true;

        int vertical =
            1 +
            CountDirection(types, position, 0, -1) +
            CountDirection(types, position, 0, 1);

        return vertical >= 3;
    }

    private static int CountDirection(
        TileType?[,] types,
        BoardPosition origin,
        int dx,
        int dy)
    {
        var type = types[origin.X, origin.Y];

        if (type is null)
            return 0;

        int width = types.GetLength(0);
        int height = types.GetLength(1);

        int x = origin.X + dx;
        int y = origin.Y + dy;

        int count = 0;

        while (x >= 0 && x < width &&
               y >= 0 && y < height)
        {
            if (types[x, y] != type)
                break;

            count++;

            if (count == 2)
                break;

            x += dx;
            y += dy;
        }

        return count;
    }
}