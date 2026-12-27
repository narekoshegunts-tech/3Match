using Game.Gameplay.Tiles;

namespace Game.Gameplay.Board;

public sealed class TileRemoval
{
    private readonly Board _board;

    public event Action? TileRemoved;

    public TileRemoval(Board board)
    {
        _board = board;
    }

    public bool Remove(Tile tile)
    {
        BoardPosition position = tile.Position;

        if (!_board.Contains(position))
            return false;

        if (!ReferenceEquals(
                _board.GetTile(position), tile))
        {
            return false;
        }

        _board.RemoveTile(position);

        TileRemoved?.Invoke();

        return true;
    }
}