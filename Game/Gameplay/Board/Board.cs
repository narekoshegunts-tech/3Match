using Game.Gameplay.Tiles;

namespace Game.Gameplay.Board;

public sealed class Board
{
    private readonly Tile?[,] _tiles;

    public int Width { get; }
    public int Height { get; }

    public Board(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Width = width;
        Height = height;

        _tiles = new Tile?[width, height];
    }

    public bool Contains(BoardPosition position)
    {
        return position.X >= 0 &&
               position.X < Width &&
               position.Y >= 0 &&
               position.Y < Height;
    }

    public Tile? GetTile(BoardPosition position)
    {
        ValidatePosition(position);

        return _tiles[position.X, position.Y];
    }

    public void SetTile(BoardPosition position, Tile tile)
    {
        ArgumentNullException.ThrowIfNull(tile);
        ValidatePosition(position);

        if (GetTile(position) != null)
            throw new InvalidOperationException(
                "Target cell is already occupied.");

        if (Contains(tile.Position) &&
            ReferenceEquals(GetTile(tile.Position), tile))
        {
            throw new InvalidOperationException(
                "Tile is already on the board.");
        }

        _tiles[position.X, position.Y] = tile;
        tile.Position = position;
    }

    public Tile? RemoveTile(BoardPosition position)
    {
        ValidatePosition(position);

        Tile? tile = _tiles[position.X, position.Y];

        _tiles[position.X, position.Y] = null;

        return tile;
    }

    public void Swap(BoardPosition first, BoardPosition second)
    {
        ValidatePosition(first);
        ValidatePosition(second);

        Tile? firstTile = _tiles[first.X, first.Y];
        Tile? secondTile = _tiles[second.X, second.Y];

        _tiles[first.X, first.Y] = secondTile;
        _tiles[second.X, second.Y] = firstTile;

        if (firstTile != null)
            firstTile.Position = second;

        if (secondTile != null)
            secondTile.Position = first;
    }

    private void ValidatePosition(BoardPosition position)
    {
        if (!Contains(position))
        {
            throw new ArgumentOutOfRangeException(
                nameof(position),
                position,
                "Position is outside the board.");
        }
    }
}