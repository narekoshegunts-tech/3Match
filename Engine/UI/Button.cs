using System.Numerics;
using Engine.Input;
using Engine.Objects.Components;

namespace Engine.UI;

public sealed class Button : Behaviour
{
    private bool _interactable = true;
    private bool _pressed;

    public Vector2 Size { get; set; } = new(200, 60);

    public Vector2 Pivot { get; set; } = new(0.5f, 0.5f);

    public bool Interactable
    {
        get => _interactable;

        set
        {
            if (_interactable == value)
                return;

            _interactable = value;

            if (!value)
                ResetState();

            UpdateState();
        }
    }

    public bool IsHovered { get; private set; }

    public bool IsPressed => _pressed && IsHovered;

    public ButtonState State { get; private set; }
        = ButtonState.Normal;

    public event Action? Clicked;

    public event Action<ButtonState>? StateChanged;

    public override void Update()
    {
        if (!Interactable)
            return;

        IsHovered = ContainsPoint(
            Input.Input.MousePosition);

        if (Input.Input.GetMouseButtonDown(MouseButton.Left))
        {
            _pressed = IsHovered;
        }

        bool shouldClick = false;

        if (Input.Input.GetMouseButtonUp(MouseButton.Left))
        {
            shouldClick = _pressed && IsHovered;

            _pressed = false;
        }

        UpdateState();

        if (shouldClick)
            Clicked?.Invoke();
    }

    public override void OnDisable()
    {
        ResetState();

        UpdateState();
    }

    public override void OnDestroy()
    {
        Clicked = null;
        StateChanged = null;
    }

    public bool ContainsPoint(Vector2 point)
    {
        var matrix = GameObject.Transform.WorldMatrix;

        if (!Matrix3x2.Invert(matrix, out var inverse))
            return false;

        var localPoint = Vector2.Transform(point, inverse);

        var min = -Size * Pivot;
        var max = min + Size;

        return localPoint.X >= min.X &&
               localPoint.X <= max.X &&
               localPoint.Y >= min.Y &&
               localPoint.Y <= max.Y;
    }

    private void UpdateState()
    {
        var state = GetState();

        if (State == state)
            return;

        State = state;

        StateChanged?.Invoke(State);
    }

    private ButtonState GetState()
    {
        if (!Interactable)
            return ButtonState.Disabled;

        if (IsPressed)
            return ButtonState.Pressed;

        if (IsHovered)
            return ButtonState.Hovered;

        return ButtonState.Normal;
    }

    private void ResetState()
    {
        _pressed = false;
        IsHovered = false;
    }
}