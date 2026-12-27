using Game.Gameplay.Board;
using Game.Gameplay.Session;
using Game.Input;
using Game.Sequences.Board;
using Game.Sequences.Matching;

namespace Game.Sequences.Session;

public sealed class GameSessionSequence
{
    private readonly BoardEntranceSequence _entrance;
    private readonly CascadeSequence _cascade;
    private readonly TimerSequence _timer;

    private readonly BoardInteraction _interaction;

    private readonly Score _score;
    private readonly GameTimer _gameTimer;
    private readonly TileRemoval _tileRemoval;

    private readonly int _pointsPerTile;

    public GameSessionSequence(
        BoardEntranceSequence entrance,
        CascadeSequence cascade,
        TimerSequence timer,
        BoardInteraction interaction,
        Score score,
        GameTimer gameTimer,
        TileRemoval tileRemoval,
        int pointsPerTile)
    {
        _entrance = entrance;
        _cascade = cascade;
        _timer = timer;

        _interaction = interaction;

        _score = score;
        _gameTimer = gameTimer;
        _tileRemoval = tileRemoval;

        _pointsPerTile = pointsPerTile;
    }

    public async Task ExecuteAsync(
        Action<int> onFinished,
        CancellationToken cancellationToken)
    {
        void OnTileRemoved()
        {
            if (!cancellationToken.IsCancellationRequested)
                _score.Add(_pointsPerTile);
        }

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            await _entrance.ExecuteAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            await _cascade.ExecuteAsync();

            cancellationToken.ThrowIfCancellationRequested();

            _tileRemoval.TileRemoved += OnTileRemoved;

            _gameTimer.Finished += _interaction.Disable;

            _interaction.Enable();

            await _timer.ExecuteAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            _interaction.Disable();

            await _interaction.WaitForCompletionAsync(
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            if (_interaction.IsFaulted)
                return;

            onFinished(_score.Value);
        }
        finally
        {
            _tileRemoval.TileRemoved -= OnTileRemoved;

            _gameTimer.Finished -= _interaction.Disable;

            if (!cancellationToken.IsCancellationRequested)
                _interaction.Disable();
        }
    }
}