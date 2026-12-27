using Game.Gameplay.Board;
using Game.Gameplay.Tiles;
using Game.Presentation.Board;

namespace Game.Sequences.Board;

public sealed class RefillSequence
{
    private readonly BoardRefill _refill;
    private readonly BoardView _view;

    private readonly int[] _columnCounts;
    private readonly float _secondsPerCell;

    public RefillSequence(
        BoardRefill refill,
        BoardView view,
        int boardWidth,
        float secondsPerCell)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(boardWidth);

        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(secondsPerCell);

        _refill = refill;
        _view = view;

        _columnCounts = new int[boardWidth];
        _secondsPerCell = secondsPerCell;
    }

    public Task ExecuteAsync()
    {
        IReadOnlyList<Tile> tiles = _refill.Fill();

        if (tiles.Count == 0)
            return Task.CompletedTask;

        Array.Clear(_columnCounts);

        foreach (Tile tile in tiles)
        {
            _columnCounts[tile.Position.X]++;
        }

        var animations = new Task[tiles.Count];

        for (int i = 0; i < tiles.Count; i++)
        {
            Tile tile = tiles[i];

            int distance =
                _columnCounts[tile.Position.X];

            var spawnPosition = new BoardPosition(
                tile.Position.X,
                tile.Position.Y - distance);

            _view.AddTile(tile, spawnPosition);

            float duration =
                distance * _secondsPerCell;

            animations[i] = _view.AnimatePositionAsync(
                tile,
                duration);
        }

        return Task.WhenAll(animations);
    }
}