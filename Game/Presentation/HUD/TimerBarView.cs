using System.Numerics;

using Engine.Rendering;
using Engine.Rendering.Primitives;

namespace Game.Presentation.HUD;

public sealed class TimerBarView
{
    private readonly RectangleRenderer _renderer;

    private readonly Vector2 _fullSize;

    private readonly Color _normalColor;
    private readonly Color _warningColor;

    private readonly float _warningThreshold;

    public TimerBarView(
        RectangleRenderer renderer,
        Color normalColor,
        Color warningColor,
        float warningThreshold)
    {
        _renderer = renderer;

        _fullSize = renderer.Size;

        _normalColor = normalColor;
        _warningColor = warningColor;

        _warningThreshold = warningThreshold;
    }

    public void SetProgress(float progress)
    {
        progress = Math.Clamp(progress, 0f, 1f);

        _renderer.Size = new Vector2(
            _fullSize.X * progress,
            _fullSize.Y);

        _renderer.Color =
            progress <= _warningThreshold
                ? _warningColor
                : _normalColor;

        _renderer.Enabled = progress > 0f;
    }
}