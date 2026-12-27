using Game.Gameplay.Board;
using Game.Presentation.Board;
using GameBoard = Game.Gameplay.Board.Board;

namespace Game.Sequences.Board;

public sealed class ShuffleSequence
{
    private readonly GameBoard _board;
    private readonly BoardShuffler _shuffler;
    private readonly BoardView _view;
    private readonly float _duration;

    public ShuffleSequence(
        GameBoard board,
        BoardShuffler shuffler,
        BoardView view,
        float duration)
    {
        _board = board;
        _shuffler = shuffler;
        _view = view;
        _duration = duration;
    }

    public async Task<bool> ExecuteAsync()
    {
        if (!_shuffler.TryShuffle(_board))
            return false;

        var animations = new List<Task>(
            _board.Width * _board.Height);

        for (int y = 0; y < _board.Height; y++)
        {
            for (int x = 0; x < _board.Width; x++)
            {
                var position = new BoardPosition(x, y);

                var tile = _board.GetTile(position);

                if (tile is null)
                    continue;

                animations.Add(
                    _view.AnimatePositionAsync(
                        tile,
                        position,
                        _duration));
            }
        }

        await Task.WhenAll(animations);

        return true;
    }
}