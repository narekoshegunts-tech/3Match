using System.Numerics;

using Engine.Animation;
using Engine.Core;
using Engine.Objects;
using Engine.Rendering.Sprites;
using Engine.Scheduling;

namespace Game.Presentation.Bonuses;

public sealed class ExplosionView
{
    private readonly GameObject _gameObject;
    private readonly SpriteRenderer _renderer;

    public ExplosionView(
        GameObject gameObject,
        SpriteRenderer renderer)
    {
        _gameObject = gameObject;
        _renderer = renderer;
    }

    public async Task PlayAsync(
        Vector2 targetScale,
        float duration)
    {
        try
        {
            _gameObject.Transform.LocalScale =
                targetScale * 0.1f;

            var scaleAnimation = Tween.ScaleTo(
                _gameObject.Transform,
                targetScale,
                duration).AsTask();

            var fadeAnimation = FadeOutAsync(duration);

            await Task.WhenAll(
                scaleAnimation,
                fadeAnimation);
        }
        finally
        {
            _gameObject.Destroy();
        }
    }

    private async Task FadeOutAsync(float duration)
    {
        var color = _renderer.Tint;

        double startTime = Time.ElapsedTime;

        while (true)
        {
            float progress = Math.Clamp(
                (float)(Time.ElapsedTime - startTime) / duration,
                0f,
                1f);

            _renderer.Tint = color with
            {
                A = (byte)(color.A * (1f - progress))
            };

            if (progress >= 1f)
                return;

            await Scheduler.NextFrame();
        }
    }
}