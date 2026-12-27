using Game.Gameplay.Tiles;

namespace Game.Gameplay.Board;

public sealed class BoardGenerator
{
    private static readonly TileType[] TileTypes =
        Enum.GetValues<TileType>();

    private readonly Random _random;
    private readonly TilePool _tilePool;

    public BoardGenerator(
        Random random,
        TilePool tilePool)
    {
        _random = random;
        _tilePool = tilePool;
    }

    public Board Generate(int width, int height)
    {
        var board = new Board(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var position = new BoardPosition(x, y);

                TileType type = GetRandomTileType(
                    board,
                    position);

                Tile tile = _tilePool.Rent(
                    type,
                    position);

                board.SetTile(position, tile);
            }
        }

        return board;
    }

    private TileType GetRandomTileType(
        Board board,
        BoardPosition position)
    {
        TileType? horizontalForbidden =
            GetHorizontalForbiddenType(board, position);

        TileType? verticalForbidden =
            GetVerticalForbiddenType(board, position);

        Span<TileType> allowedTypes =
            stackalloc TileType[TileTypes.Length];

        int count = 0;

        foreach (TileType type in TileTypes)
        {
            if (type == horizontalForbidden ||
                type == verticalForbidden)
            {
                continue;
            }

            allowedTypes[count++] = type;
        }

        return allowedTypes[_random.Next(count)];
    }

    private static TileType? GetHorizontalForbiddenType(
        Board board,
        BoardPosition position)
    {
        if (position.X < 2)
            return null;

        Tile? first = board.GetTile(
            new BoardPosition(
                position.X - 1,
                position.Y));

        Tile? second = board.GetTile(
            new BoardPosition(
                position.X - 2,
                position.Y));

        if (first != null &&
            second != null &&
            first.Type == second.Type)
        {
            return first.Type;
        }

        return null;
    }

    private static TileType? GetVerticalForbiddenType(
        Board board,
        BoardPosition position)
    {
        if (position.Y < 2)
            return null;

        Tile? first = board.GetTile(
            new BoardPosition(
                position.X,
                position.Y - 1));

        Tile? second = board.GetTile(
            new BoardPosition(
                position.X,
                position.Y - 2));

        if (first != null &&
            second != null &&
            first.Type == second.Type)
        {
            return first.Type;
        }

        return null;
    }
}