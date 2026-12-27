using Engine.Scheduling;
using Game.Gameplay.Board;
using Game.Gameplay.Tiles;
using Game.Presentation.Board;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Sequences.Board;

public sealed class BoardEntranceSequence
{
    private readonly GameBoard _board;
    private readonly BoardView _view;

    private readonly float _duration;
    private readonly float _columnDelay;
    private readonly float _tileDelay;

    public BoardEntranceSequence(
        GameBoard board,
        BoardView view,
        float duration,
        float columnDelay,
        float tileDelay)
    {
        _board = board;
        _view = view;

        _duration = duration;
        _columnDelay = columnDelay;
        _tileDelay = tileDelay;
    }

    public async Task ExecuteAsync(
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var animations = new List<Task>(
            _board.Width * _board.Height);

        for (int x = 0; x < _board.Width; x++)
        {
            for (int y = _board.Height - 1; y >= 0; y--)
            {
                var position = new BoardPosition(x, y);

                Tile? tile = _board.GetTile(position);

                if (tile == null)
                    continue;

                var spawnPosition = new BoardPosition(
                    x, y - _board.Height);

                float delay =
                    x * _columnDelay +
                    (_board.Height - 1 - y) * _tileDelay;

                animations.Add(
                    AnimateTileAsync(
                        tile,
                        spawnPosition,
                        delay,
                        cancellationToken));
            }
        }

        await Task.WhenAll(animations);

        cancellationToken.ThrowIfCancellationRequested();
    }

    private async Task AnimateTileAsync(
        Tile tile,
        BoardPosition spawnPosition,
        float delay,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (delay > 0f)
        {
            await Scheduler.Delay(
                delay,
                cancellationToken);
        }

        cancellationToken.ThrowIfCancellationRequested();

        _view.AddTile(tile, spawnPosition);

        await _view.AnimatePositionAsync(
            tile,
            _duration);

        cancellationToken.ThrowIfCancellationRequested();
    }
}