using Engine.Rendering;
using Engine.Rendering.Primitives;
using Engine.UI;

namespace Game.Presentation.UI;

public sealed class ButtonView
{
    private readonly RectangleRenderer _renderer;

    private readonly Color _normalColor;
    private readonly Color _hoveredColor;
    private readonly Color _pressedColor;
    private readonly Color _disabledColor;

    public ButtonView(
        Button button,
        RectangleRenderer renderer,
        Color normalColor,
        Color hoveredColor,
        Color pressedColor,
        Color disabledColor)
    {
        _renderer = renderer;

        _normalColor = normalColor;
        _hoveredColor = hoveredColor;
        _pressedColor = pressedColor;
        _disabledColor = disabledColor;

        button.StateChanged += SetState;

        SetState(button.State);
    }

    private void SetState(ButtonState state)
    {
        _renderer.Color = state switch
        {
            ButtonState.Normal => _normalColor,

            ButtonState.Hovered => _hoveredColor,

            ButtonState.Pressed => _pressedColor,

            ButtonState.Disabled => _disabledColor,

            _ => throw new ArgumentOutOfRangeException(
                nameof(state))
        };
    }
}