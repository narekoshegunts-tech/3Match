using Game.Gameplay.Board;
using Game.Gameplay.Interaction;
using Game.Gameplay.Tiles;
using Game.Presentation.Board;
using Game.Sequences;
using Game.Sequences.Matching;

namespace Game.Input;

public sealed class BoardInteraction
{
    private readonly BoardInput _input;
    private readonly TileSelection _selection;
    private readonly SwapSequence _swap;

    private readonly CancellationToken _lifetimeToken;
    private readonly Action<Exception> _onError;

    private Task _swapTask = Task.CompletedTask;

    private bool _isEnabled;

    public bool IsFaulted => _swap.IsFaulted;

    public BoardInteraction(
        BoardInput input,
        TileSelection selection,
        BoardView view,
        SwapSequence swap,
        CancellationToken lifetimeToken,
        Action<Exception> onError)
    {
        _input = input;
        _selection = selection;
        _swap = swap;

        _lifetimeToken = lifetimeToken;
        _onError = onError;

        _input.IsBlocked = true;

        _input.CellClicked += _selection.Select;

        _selection.SelectionChanged +=
            view.OnSelectionChanged;

        _selection.SwapRequested += OnSwapRequested;

        _swap.RunningChanged += OnRunningChanged;
    }

    public void Enable()
    {
        _isEnabled = true;

        UpdateInputState();
    }

    public void Disable()
    {
        _isEnabled = false;

        UpdateInputState();

        if (!_lifetimeToken.IsCancellationRequested)
            _selection.Clear();
    }

    public Task WaitForCompletionAsync(
        CancellationToken cancellationToken)
    {
        return _swapTask.WaitAsync(cancellationToken);
    }

    private void OnSwapRequested(
        Tile first,
        Tile second)
    {
        if (_input.IsBlocked ||
            !_swapTask.IsCompleted ||
            _lifetimeToken.IsCancellationRequested)
        {
            return;
        }

        _swapTask = ExecuteSwapAsync(first, second);
    }

    private async Task ExecuteSwapAsync(
        Tile first,
        Tile second)
    {
        try
        {
            await _swap.ExecuteAsync(first, second);
        }
        catch (OperationCanceledException)
            when (_lifetimeToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _isEnabled = false;

            UpdateInputState();

            if (!_lifetimeToken.IsCancellationRequested)
                _onError(exception);
        }
    }

    private void OnRunningChanged(bool running)
    {
        UpdateInputState();
    }

    private void UpdateInputState()
    {
        _input.IsBlocked =
            !_isEnabled ||
            _swap.IsRunning ||
            _swap.IsFaulted ||
            _lifetimeToken.IsCancellationRequested;
    }
}