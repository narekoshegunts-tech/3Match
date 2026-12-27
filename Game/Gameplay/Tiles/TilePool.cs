using Game.Gameplay.Board;

namespace Game.Gameplay.Tiles;

public sealed class TilePool
{
    private readonly Stack<Tile> _available;
    private readonly HashSet<Tile> _rented;

    public int AvailableCount => _available.Count;

    public TilePool(int capacity)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(capacity);

        _available = new Stack<Tile>(capacity);
        _rented = new HashSet<Tile>(capacity);

        for (int i = 0; i < capacity; i++)
        {
            _available.Push(new Tile());
        }
    }

    public Tile Rent(
        TileType type,
        BoardPosition position)
    {
        if (!_available.TryPop(out Tile? tile))
        {
            throw new InvalidOperationException(
                "Tile pool is exhausted.");
        }

        if (!_rented.Add(tile))
        {
            throw new InvalidOperationException(
                "Tile is already rented.");
        }

        tile.Initialize(type, position);

        return tile;
    }

    public void Return(Tile tile)
    {
        if (!_rented.Remove(tile))
        {
            throw new InvalidOperationException(
                "Tile does not belong to the rented collection.");
        }

        _available.Push(tile);
    }
}