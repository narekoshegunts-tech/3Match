using Engine.Input;
using Engine.Objects.Components;
using Game.Gameplay.Board;
using Game.Presentation.Board;

namespace Game.Input;

public sealed class BoardInput : Behaviour
{
    private readonly BoardLayout _layout;

    public bool IsBlocked { get; set; }

    public event Action<BoardPosition>? CellClicked;

    public BoardInput(BoardLayout layout)
    {
        _layout = layout;
    }

    public override void Update()
    {
        if (IsBlocked)
            return;

        if (!Engine.Input.Input.GetMouseButtonDown(
                MouseButton.Left))
        {
            return;
        }

        BoardPosition position = _layout.ToBoard(
            Engine.Input.Input.MousePosition);

        CellClicked?.Invoke(position);
    }
}