using Game.Gameplay.Board;
using Game.Gameplay.Tiles;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Gameplay.Gravity;

public sealed class GravitySystem
{
    private readonly GameBoard _board;

    public GravitySystem(GameBoard board)
    {
        _board = board;
    }

    public IReadOnlyList<TileMovement> Apply()
    {
        var movements = new List<TileMovement>();

        for (int x = 0; x < _board.Width; x++)
        {
            int writeY = _board.Height - 1;

            for (int readY = _board.Height - 1;
                 readY >= 0;
                 readY--)
            {
                var from = new BoardPosition(x, readY);

                Tile? tile = _board.GetTile(from);

                if (tile == null)
                    continue;

                if (readY != writeY)
                {
                    var to = new BoardPosition(x, writeY);

                    _board.Swap(from, to);

                    movements.Add(
                        new TileMovement(tile, from, to));
                }

                writeY--;
            }
        }

        return movements;
    }
}