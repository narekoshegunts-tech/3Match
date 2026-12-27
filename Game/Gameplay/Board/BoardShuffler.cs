using Game.Gameplay.Interaction;
using Game.Gameplay.Matching;
using Game.Gameplay.Tiles;

namespace Game.Gameplay.Board;

public sealed class BoardShuffler
{
    private const int MaxAttempts = 1000;

    private readonly Random _random;
    private readonly AvailableMoveFinder _moveFinder;

    public BoardShuffler(
        Random random,
        AvailableMoveFinder moveFinder)
    {
        _random = random;
        _moveFinder = moveFinder;
    }

    public bool TryShuffle(Board board)
    {
        int count = board.Width * board.Height;

        var tiles = new Tile[count];

        var types = new TileType?[
            board.Width,
            board.Height];

        CollectTiles(board, tiles);

        for (int attempt = 0; attempt < MaxAttempts; attempt++)
        {
            Shuffle(tiles);

            FillTypes(board, tiles, types);

            if (!_moveFinder.HasAvailableMoves(types))
                continue;

            ApplyShuffle(board, tiles);

            return true;
        }

        return false;
    }

    private static void CollectTiles(
        Board board,
        Tile[] tiles)
    {
        int index = 0;

        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width; x++)
            {
                var position = new BoardPosition(x, y);

                tiles[index++] =
                    board.GetTile(position)
                    ?? throw new InvalidOperationException(
                        "Cannot shuffle an incomplete board.");
            }
        }
    }

    private void Shuffle(Tile[] tiles)
    {
        for (int i = tiles.Length - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);

            (tiles[i], tiles[j]) =
                (tiles[j], tiles[i]);
        }
    }

    private static void FillTypes(
        Board board,
        Tile[] tiles,
        TileType?[,] types)
    {
        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width; x++)
            {
                int index = y * board.Width + x;

                types[x, y] = tiles[index].Type;
            }
        }
    }

    private static void ApplyShuffle(
        Board board,
        Tile[] tiles)
    {
        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width; x++)
            {
                board.RemoveTile(new BoardPosition(x, y));
            }
        }

        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width; x++)
            {
                int index = y * board.Width + x;

                board.SetTile(
                    new BoardPosition(x, y),
                    tiles[index]);
            }
        }
    }
}