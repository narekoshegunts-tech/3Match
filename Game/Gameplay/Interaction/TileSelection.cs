using Game.Gameplay.Board;
using Game.Gameplay.Tiles;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Gameplay.Interaction;

public sealed class TileSelection
{
    private readonly GameBoard _board;

    public Tile? Selected { get; private set; }

    public event Action<Tile?, Tile?>? SelectionChanged;

    public event Action<Tile, Tile>? SwapRequested;

    public TileSelection(GameBoard board)
    {
        _board = board;
    }

    public void Select(BoardPosition position)
    {
        if (!_board.Contains(position))
        {
            Clear();
            return;
        }

        Tile? tile = _board.GetTile(position);

        if (tile == null)
        {
            Clear();
            return;
        }

        if (Selected == null)
        {
            SetSelected(tile);
            return;
        }

        Tile previous = Selected;

        Clear();

        if (!previous.Position.IsAdjacentTo(tile.Position))
            return;

        SwapRequested?.Invoke(previous, tile);
    }

    public void Clear()
    {
        SetSelected(null);
    }

    private void SetSelected(Tile? tile)
    {
        if (ReferenceEquals(Selected, tile))
            return;

        Tile? previous = Selected;

        Selected = tile;

        SelectionChanged?.Invoke(previous, tile);
    }
}