using Engine.Rendering;
using Engine.Rendering.Text;

namespace Game.Presentation.HUD;

public sealed class TimerView
{
    private readonly TextRenderer _renderer;

    private readonly Color _normalColor;
    private readonly Color _warningColor;

    private readonly int _warningThreshold;

    public TimerView(
        TextRenderer renderer,
        Color normalColor,
        Color warningColor,
        int warningThreshold)
    {
        _renderer = renderer;

        _normalColor = normalColor;
        _warningColor = warningColor;

        _warningThreshold = warningThreshold;
    }

    public void SetTime(int seconds)
    {
        int minutes = seconds / 60;

        int remainingSeconds = seconds % 60;

        _renderer.Text =
            $"{minutes:00}:{remainingSeconds:00}";

        _renderer.Color =
            seconds <= _warningThreshold
                ? _warningColor
                : _normalColor;
    }
}