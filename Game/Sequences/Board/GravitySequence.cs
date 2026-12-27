using Game.Gameplay.Gravity;
using Game.Presentation.Board;

namespace Game.Sequences.Board;

public sealed class GravitySequence
{
    private readonly GravitySystem _gravity;
    private readonly BoardView _view;

    private readonly float _secondsPerCell;

    public GravitySequence(
        GravitySystem gravity,
        BoardView view,
        float secondsPerCell)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(secondsPerCell);

        _gravity = gravity;
        _view = view;
        _secondsPerCell = secondsPerCell;
    }

    public Task ExecuteAsync()
    {
        IReadOnlyList<TileMovement> movements =
            _gravity.Apply();

        if (movements.Count == 0)
            return Task.CompletedTask;

        var animations = new Task[movements.Count];

        for (int i = 0; i < movements.Count; i++)
        {
            TileMovement movement = movements[i];

            float duration =
                movement.Distance * _secondsPerCell;

            animations[i] = _view.AnimatePositionAsync(
                movement.Tile,
                duration);
        }

        return Task.WhenAll(animations);
    }
}