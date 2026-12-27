using Game.Gameplay.Tiles;

namespace Game.Gameplay.Board;

public sealed class BoardRefill
{
    private static readonly TileType[] TileTypes =
        Enum.GetValues<TileType>();

    private readonly Board _board;
    private readonly TilePool _tilePool;
    private readonly Random _random;

    public BoardRefill(
        Board board,
        TilePool tilePool,
        Random random)
    {
        _board = board;
        _tilePool = tilePool;
        _random = random;
    }

    public IReadOnlyList<Tile> Fill()
    {
        var tiles = new List<Tile>(
            _tilePool.AvailableCount);

        for (int x = 0; x < _board.Width; x++)
        {
            for (int y = 0; y < _board.Height; y++)
            {
                var position = new BoardPosition(x, y);

                if (_board.GetTile(position) != null)
                    break;

                TileType type =
                    TileTypes[_random.Next(TileTypes.Length)];

                Tile tile = _tilePool.Rent(
                    type,
                    position);

                _board.SetTile(position, tile);

                tiles.Add(tile);
            }
        }

        return tiles;
    }
}