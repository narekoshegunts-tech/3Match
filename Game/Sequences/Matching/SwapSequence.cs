using Game.Gameplay.Interaction;
using Game.Gameplay.Matching;
using Game.Gameplay.Tiles;
using Game.Presentation.Board;

namespace Game.Sequences.Matching;

public sealed class SwapSequence
{
    private readonly TileSwap _swap;
    private readonly BoardView _view;
    private readonly CascadeSequence _cascade;

    private readonly float _duration;

    public bool IsRunning { get; private set; }

    public bool IsFaulted { get; private set; }

    public event Action<bool>? RunningChanged;

    public SwapSequence(
        TileSwap swap,
        BoardView view,
        CascadeSequence cascade,
        float duration)
    {
        _swap = swap;
        _view = view;
        _cascade = cascade;
        _duration = duration;
    }

    public async Task ExecuteAsync(
        Tile first,
        Tile second)
    {
        if (IsRunning || IsFaulted ||
            !_swap.CanSwap(first, second))
        {
            return;
        }

        IsRunning = true;

        try
        {
            RunningChanged?.Invoke(true);

            _swap.Swap(first, second);

            await _view.AnimateSwapAsync(
                first,
                second,
                _duration);

            IReadOnlyList<Match> matches =
                _swap.FindCreatedMatches(first, second);

            if (matches.Count == 0)
            {
                _swap.Swap(first, second);

                await _view.AnimateSwapAsync(
                    first,
                    second,
                    _duration);

                return;
            }

            await _cascade.ExecuteAsync(
                matches,
                first,
                second);
        }
        catch
        {
            IsFaulted = true;

            throw;
        }
        finally
        {
            IsRunning = false;

            RunningChanged?.Invoke(false);
        }
    }
}